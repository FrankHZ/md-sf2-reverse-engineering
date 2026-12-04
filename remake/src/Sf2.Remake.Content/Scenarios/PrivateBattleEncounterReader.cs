using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;

namespace Sf2.Remake.Content.Scenarios;

// Selected private identities are separate from the shared encounter format and gameplay rules.
public sealed class PrivateBattleEncounterReader
{
    public const string Repository = "https://github.com/ShiningForceCentral/SF2DISASM.git";
    public const string UpstreamCommit = "c834c652b6862bc5679fd7f69a38a7093206efc6";
    public const string PlacementExportDigest = "32EEAE9AFB01DC38A1BAA99EE2E0B4C0B48F8A676F69771A5F5C52A2FC7E4C60";
    public const string SceneExportDigest = "DB9CCC8A40EBC1E0DB23C3EE5BDD67CAF026EF3EBD280B819FAB40E739BAD567";
    public const string CompressedTerrainDigest = "A0E6B0D4F656C7BD893923330148B3F9366CA7D839F5A0676272A2C95DAABC4A";
    private const string PlacementSourceDigest = "DBE89C24807B4577F741FC0EB6EDAE3386F1C47F8712CA2586AE945EDFEDD94B";
    private const string Placement02Digest = "4769B0E79B6516F6AE0EA1F4BE4B3C6D7FC06A18E1AE491090676F3A2C9AA524";
    private const string Scene02Digest = "76BEAFD66090CC8719BC0125EE82E356401FE070D2E161736DD7EFA2D24C39E7";
    private const string Terrain02Digest = "9577ADEF7B0222733F2D6F26C879CDE4076BBDE0906193A6E3F48FD9F1045789";
    private const string Source02Digest = "0FCEEB266BA2B6D1A1529D5B3A2539EEA65C3A1D33E01B09C036A0967FCD612C";
    private readonly string _placementPath, _scenePath, _terrainPath;

    public PrivateBattleEncounterReader(string placementPath, string scenePath, string terrainPath)
    {
        foreach (string path in new[] { placementPath, scenePath, terrainPath })
            if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path))
                throw new ArgumentException("Explicit fully qualified paths are required for all three private encounter inputs.");
        _placementPath = placementPath; _scenePath = scenePath; _terrainPath = terrainPath;
    }

    public BattleEncounterReadResult Read()
    {
        try
        {
            byte[] placement = ReadInput(_placementPath, Pins.Values.Select(pin => pin.Placement), "placement", null, 65536);
            using var selection = JsonDocument.Parse(placement);
            int id = selection.RootElement.GetProperty("battle").GetProperty("id").GetInt32();
            var pin = Pin(id);
            byte[] scene = ReadInput(_scenePath, pin.Scene, "scene");
            byte[] stored = ReadInput(_terrainPath, pin.Terrain, "terrain", pin.TerrainRange.LengthBytes);
            byte[] terrain;
            try { terrain = StackCompressedGraphicsDecoder.Decode(stored, 2304).Output; }
            catch (InvalidDataException) { throw Invalid("terrain", "The selected terrain failed bounded Stack decoding."); }
            var result = Decode(placement, scene, terrain);
            if (result is BattleEncounterReadAccepted accepted) RequireSelectedSource(accepted.Definition);
            return result;
        }
        catch (EncounterReadException error) { return new BattleEncounterReadRejected(error.Diagnostic); }
    }

    // Same parser used after real private file/decoder admission. It does not assert private file trust.
    internal static BattleEncounterReadResult Decode(byte[] placement, byte[] scene, byte[] terrain)
    {
        try { return new BattleEncounterReadAccepted(Parse(placement, scene, terrain)); }
        catch (EncounterReadException error) { return new BattleEncounterReadRejected(error.Diagnostic); }
        catch (JsonException) { return new BattleEncounterReadRejected(new("document", "The encounter JSON is invalid.")); }
    }

    private static BattleEncounterDefinition Parse(byte[] placementBytes, byte[] sceneBytes, byte[] terrain)
    {
        Require(placementBytes.Length is > 0 and <= 65536, "placement", "The document length is invalid.");
        Require(sceneBytes.Length is > 0 and <= 65536, "scene", "The document length is invalid.");
        Require(terrain.Length == 2304 && terrain.All(value => value <= 8 || value == 255), "terrain", "Retain the complete raw 48-by-48 terrain.");
        using var placementDocument = JsonDocument.Parse(placementBytes, new JsonDocumentOptions { MaxDepth = 32 });
        using var sceneDocument = JsonDocument.Parse(sceneBytes, new JsonDocumentOptions { MaxDepth = 32 });
        var placement = placementDocument.RootElement; var scene = sceneDocument.RootElement;
        Properties(placement, "placement", "schemaVersion", "provenance", "battle", "romRange", "counts", "entities", "aiRegions", "aiPoints");
        Properties(scene, "scene", "schemaVersion", "provenance", "battle", "map", "scene", "terrain");
        Number(placement, "schemaVersion", 1, 1, "placement.schemaVersion");
        Number(scene, "schemaVersion", 1, 1, "scene.schemaVersion");
        var placementSource = Source(placement.GetProperty("provenance"), false);
        var terrainSource = Source(scene.GetProperty("provenance"), true);
        Require(placementSource.Repository == terrainSource.Repository, "provenance.repository", "Source repositories must agree.");
        Require(placementSource.Commit == terrainSource.Commit, "provenance.commit", "Source commits must agree.");
        var battle = Battle(placement.GetProperty("battle"));
        Require(battle == Battle(scene.GetProperty("battle")), "battle", "Placement and scene must select the same battle.");
        var placementRange = Range(placement.GetProperty("romRange"), "romRange");
        var map = scene.GetProperty("map");
        Properties(map, "map", "id", "x", "y", "width", "height", "triggerX", "triggerY");
        var area = new EncounterArea(Byte(map, "id"), Byte(map, "x"), Byte(map, "y"),
            (byte)Number(map, "width", 1, 48, "map.width"), (byte)Number(map, "height", 1, 48, "map.height"), Byte(map, "triggerX"), Byte(map, "triggerY"));
        bool Within(EncounterPoint point) => point.X < area.Width && point.Y < area.Height;
        var selection = scene.GetProperty("scene");
        Properties(selection, "scene.selection", "customBackgroundExpression", "enemyLeaderPresent", "halfExperience");
        var sceneData = new EncounterScene(Text(selection, "customBackgroundExpression"), Boolean(selection, "enemyLeaderPresent"), Boolean(selection, "halfExperience"));
        var counts = placement.GetProperty("counts");
        Properties(counts, "counts", "allies", "enemies", "aiRegions", "aiPoints");
        int allies = Number(counts, "allies", 0, 30, "counts.allies"), enemies = Number(counts, "enemies", 0, 32, "counts.enemies");
        int regionCount = Number(counts, "aiRegions", 0, 16, "counts.aiRegions"), pointCount = Number(counts, "aiPoints", 0, 255, "counts.aiPoints");
        var entities = Array(placement, "entities", allies + enemies).EnumerateArray().Select(entity =>
        {
            Properties(entity, "entities", "id", "kind", "identityExpression", "x", "y", "aiCommandsetExpression", "itemExpression", "behavior");
            var kind = Text(entity, "kind") switch { "ally" => EncounterEntityKind.Ally, "enemy" => EncounterEntityKind.Enemy,
                _ => throw Invalid("entities.kind", "Unknown entity kind.") };
            var behavior = entity.GetProperty("behavior");
            Properties(behavior, "entities.behavior", "primaryOrderExpression", "primaryRegion", "secondaryOrderExpression", "secondaryRegion", "filler", "spawnExpression");
            return new EncounterPlacement(Byte(entity, "id"), kind, Text(entity, "identityExpression"), Position(entity),
                Text(entity, "aiCommandsetExpression"), Text(entity, "itemExpression"),
                new(Text(behavior, "primaryOrderExpression"), Byte(behavior, "primaryRegion"), Text(behavior, "secondaryOrderExpression"),
                    Byte(behavior, "secondaryRegion"), Byte(behavior, "filler"), Text(behavior, "spawnExpression")));
        }).ToArray();
        Require(entities.Count(entity => entity.Kind == EncounterEntityKind.Ally) == allies, "counts.allies", "Declared side counts must match the entities.");
        Require(entities.Count(entity => entity.Kind == EncounterEntityKind.Enemy) == enemies, "counts.enemies", "Declared side counts must match the entities.");
        Require(entities.Select(entity => entity.Id).Distinct().Count() == entities.Length, "entities", "Entity IDs must be unique.");
        // Only this literal establishes deployed geometry. Other spawn expressions and their raw
        // coordinates survive for a future resolver; importing them does not execute a spawn rule.
        var starting = entities.Where(entity => entity.Behavior.SpawnExpression == "STARTING").ToArray();
        Require(starting.All(entity => Within(entity.Position)), "entities", "STARTING placements must lie within the battle area.");
        Require(starting.Select(entity => entity.Position).Distinct().Count() == starting.Length, "entities", "STARTING placements must not overlap.");
        var regions = Array(placement, "aiRegions", regionCount).EnumerateArray().Select(region =>
        {
            Properties(region, "aiRegions", "id", "vertexCount", "unknown", "vertices", "trailingBytes");
            int count = Number(region, "vertexCount", 3, 4, "aiRegions.vertexCount");
            var vertices = Array(region, "vertices", 4).EnumerateArray().Take(count).Select(point =>
            { Properties(point, "aiRegions.vertices", "x", "y"); return Position(point); }).ToArray();
            // Region vertices describe polygon edges in the 48x48 battle grid,
            // not deployed cells. Moun's southern edge is y=38, equal to the
            // playable area's height. Keep placement bounds separate, as in the
            // existing activation-region consumer.
            Require(vertices.All(point => point.X < 48 && point.Y < 48) && vertices.Distinct().Count() == count &&
                Cross(vertices[0], vertices[1], vertices[^1]) != 0 &&
                (count == 3 || Cross(vertices[2], vertices[1], vertices[3]) != 0),
                "regions", "Region vertices must be distinct, bounded and form nondegenerate triangles.");
            var trailing = Array(region, "trailingBytes", 2).EnumerateArray().Select(value => ByteValue(value, "aiRegions.trailingBytes")).ToArray();
            return new EncounterRegion((byte)Number(region, "id", 0, 15, "aiRegions.id"), Byte(region, "unknown"), vertices, trailing[0], trailing[1]);
        }).ToArray();
        Require(regions.Select(region => region.Id).Distinct().Count() == regions.Length, "regions", "Region IDs must be unique.");
        // Ally records carry unused zeroed AI operands even in spritesets with no regions.
        // Region assignment belongs to the enemy AI initialization path.
        Require(entities.Where(entity => entity.Kind == EncounterEntityKind.Enemy)
            .All(entity => ValidRegion(entity.Behavior.PrimaryRegion) && ValidRegion(entity.Behavior.SecondaryRegion)),
            "entities", "An assigned region must exist or be the absent-region value15.");
        bool ValidRegion(byte id) => id == 15 || regions.Any(region => region.Id == id);
        var points = Array(placement, "aiPoints", pointCount).EnumerateArray().Select(point =>
        { Properties(point, "aiPoints", "x", "y"); return Position(point); }).ToArray();
        Require(points.All(Within), "aiPoints", "AI points must lie within the battle area.");
        Require(placementRange.LengthBytes == 4 + entities.Length * 12 + regions.Length * 12 + points.Length * 2,
            "romRange", "The source range must match the declared record lengths.");
        var metadata = scene.GetProperty("terrain");
        Properties(metadata, "terrain", "compressedRange", "compressedSha256", "decompressedWidth", "decompressedHeight", "decompressedLengthBytes", "decompressedSha256", "valueCounts");
        var compressedRange = Range(metadata.GetProperty("compressedRange"), "terrain.compressedRange");
        string compressedHash = Digest(metadata, "compressedSha256"), terrainHash = Digest(metadata, "decompressedSha256");
        Require(compressedHash.Equals(terrainSource.SourceSha256, StringComparison.OrdinalIgnoreCase), "terrain.compressedSha256", "Compressed identity must join its source.");
        Number(metadata, "decompressedWidth", 48, 48, "terrain.decompressedWidth");
        Number(metadata, "decompressedHeight", 48, 48, "terrain.decompressedHeight");
        Number(metadata, "decompressedLengthBytes", 2304, 2304, "terrain.decompressedLengthBytes");
        Require(terrainHash.Equals(Convert.ToHexString(SHA256.HashData(terrain)), StringComparison.OrdinalIgnoreCase), "terrain.decompressedSha256", "Decoded terrain identity drifted.");
        var valueCounts = terrain.GroupBy(value => value).ToDictionary(group => group.Key, group => group.Count());
        var declaredCounts = metadata.GetProperty("valueCounts");
        Properties(declaredCounts, "terrain.valueCounts", valueCounts.Keys.Select(value => value.ToString(CultureInfo.InvariantCulture)).ToArray());
        foreach (var (value, count) in valueCounts) Number(declaredCounts, value.ToString(CultureInfo.InvariantCulture), count, count, "terrain.valueCounts");
        return new(placementSource, terrainSource, battle, placementRange, area, sceneData, entities, regions, points,
            compressedRange, compressedHash, terrainHash, terrain, valueCounts);
    }

    internal static void RequireSelectedSource(BattleEncounterDefinition definition)
    {
        foreach (var source in new[] { definition.PlacementSource, definition.TerrainSource })
        {
            Require(source.Repository == Repository, "provenance.repository", "The selected repository drifted.");
            Require(source.Commit == UpstreamCommit, "provenance.commit", "The selected commit drifted.");
        }
        int id = definition.Battle.Id;
        var pin = Pin(id);
        Require(definition.Battle == new EncounterIdentity((byte)id, pin.Code), "battle", "The selected battle identity drifted.");
        string suffix = id.ToString("D2", CultureInfo.InvariantCulture);
        Require(definition.PlacementSource.SourcePath == $"data/battles/spritesets/spriteset{suffix}.asm", "provenance.sourcePath", "The selected placement source drifted.");
        Require(definition.PlacementSource.SourceSha256 == pin.Source, "provenance.sourceSha256", "The selected placement identity drifted.");
        Require(definition.TerrainSource.SourcePath == $"data/battles/entries/battle{pin.TerrainId:D2}/terrain.bin", "provenance.terrainSourcePath", "The selected terrain source drifted.");
        Require(definition.TerrainSource.SourceSha256 == pin.Terrain, "provenance.terrainSourceSha256", "The selected terrain identity drifted.");
        Require(definition.PlacementRange == pin.PlacementRange, "romRange", "The selected placement range drifted.");
        Require(definition.CompressedRange == pin.TerrainRange, "terrain.compressedRange", "The selected terrain range drifted.");
    }

    private sealed record EncounterPin(string Code, string Placement, string Scene, string Terrain, string Source,
        int TerrainId, EncounterRange PlacementRange, EncounterRange TerrainRange);
    private static readonly Dictionary<int, EncounterPin> Pins = new()
    {
        [0] = new("VERSUS_ALL_BOSSES", "8FE791931AE47A3652670B88BEE1DEC879AC3C51D2D9D7C4935DB33BB05C1995",
            "4E80B2856A5AB4AF74A612A65CDD53459F2AA20EA418C7F23E6C8269D4F92490",
            "02D8D18FCD78BEDD768F2ED672826385510D05ABFD416146BCF9AF9FC011746C",
            "39E31B3C0F3117EF1C03168DB44B3C6A85123CA5CF77E3F36D67084D01E97F1F",
            0, new(1782178, 1782498, 320), new(1757624, 1758020, 396)),
        [43] = new("VERSUS_ZEON", "4243A502560FC26D7B825F491A076FCA69D18A9A0CE79906FD97C41F9514216E",
            "2F924D98B03F8750465BF1695C92E510BD54B5204A13C0495D5E8E046D10D242",
            "86F7D7837C3E9146A2DED80EA4CF30C78954A5AF2061DB4DD311897F637E955D",
            "B47D9F9229E511A66431FEC6C88FD7AB5779C4EDA94C44029254BB613882544E",
            43, new(1796698, 1797054, 356), new(1773398, 1773774, 376)),
        [42] = new("VERSUS_GALAM", "3B988FF4BA6477394C93AFBAA60A1AC416F74C1E8BC9CC999B658DE05B02038C",
            "71A25B168A0459045BD67091C83A6E5BA4A8E23CE7F962848D01D694EFB806EB",
            "2FF2D547CAFD96B7D824065A355D451C3E8A7E1213544524295BF81F39D01BF7",
            "993BD91E47F132EB8E61A85A31B7FDB3166F7C4DD0B5D2A9CC09FBA3D1611EB3",
            42, new(1796272, 1796698, 426), new(1773022, 1773398, 376)),
        [41] = new("OUTSIDE_ANCIENT_TOWER", "72E6878168072D5510A70E79DD410F6BED570B1A89ABBF58A5941BF7932DBA02",
            "77220F74776970C9CC8F00DB926102285C9EAEE544EA81417C44F5CD291988BC",
            "C7E7EE9A9B2376D0C9BABA3111377DCC00D2AD68ACC2858156D976A427C7DD3C",
            "0B102C2353942B11400C65C5CF6BC81EAA801473C18D8877C9F743F79D0718EC",
            41, new(1795822, 1796272, 450), new(1772704, 1773022, 318)),
        [40] = new("VERSUS_ODD_EYE", "A17620C6A148DDB7640C4700BA09B59028FC1D29286D2EF62B6E459DCFDD3FFE",
            "E4F39E020D257B58978B2E3F66D05E6FEF87DF2B94AA31FC9B4495E4ED4151D5",
            "257E908A9DA7973403C331BE384036E708D02D67C346B1C1CB1C9D3A86C72D2A",
            "31E34E4FF6B417DFE692ECD240D5FEBA2291E3924427F53686D47A61BFFA3E09",
            40, new(1795384, 1795822, 438), new(1772358, 1772704, 346)),
        [39] = new("TO_ANCIENT_SHRINE", "A37AD3186D16831FEC5BBBE4D84DCAB2C85CB1E9D7CD33AA5F06FC4532F0EE65",
            "9A793EB651881CCB91A2F809BDC99A2D572C1FA6780D91E2AC8197B199B7D21D",
            "F55085AD22CB871C8EBA2B1B0C8CB4A1BDAC3D7A00461164EB456246E3CBD23D",
            "5817F0163F8D1F4EFACF80A6257504D03360A6B8A6640654F9ED4286DD54B40C",
            39, new(1795066, 1795384, 318), new(1771940, 1772358, 418)),
        [38] = new("VERSUS_GESHP", "72FA24A6B4C937686572588B5D86E5BF2E0856CC62B6BCF2EA96545CBF810C78",
            "DBE2DA482CE2E8B9A1743046D43B56ACEF85776FD60A73C63A47BC369319CB95",
            "1F5A9162D0B0F15AA8037D7A7E493C724C3660A0228A5A61B6D1309D39F1799E",
            "200BCB408CB69930C9B56D5FFEBBD2D6B3025F38EE7283E18FB6008CFF1E7377",
            38, new(1794640, 1795066, 426), new(1771446, 1771940, 494)),
        [37] = new("VERSUS_RED_BARON", "9A548588FE4DCF3D353495933AAC0A4684198D8A06D88A86B75F5F1806256974",
            "5BBFCD643C2C8D4150A2C68FF293BE9143A247CF40F5B6B8473A5496F7905C40",
            "D36C4E42982DDDDF6A195E2769F47C2FD6706834D0FDE5CB03755C11B2668BAA",
            "F5FFEE718844358D60E1EAC9EB5C50BFB082E61A5DBE31DE6FD98CFB39358CF0",
            37, new(1794238, 1794640, 402), new(1770936, 1771446, 510)),
        [36] = new("VERSUS_PRISM_FLOWERS", "453496B734EFC214919FB18C81E2A0721A3642D33C771470EC8C2D5A6DC18010",
            "6DBC955142286BA84C74F76D5FD7FD0387C03B14CB15916B30393D5C2F40A836",
            "EDDA416462B6EADD0EFB74294A76CEEE4E1B56B2528263845062473B9CFBC1C6",
            "3B9079533DE71B09362B02D2C068D7BFCA7A289E698709BB1313DD84E9C58790",
            36, new(1793812, 1794238, 426), new(1770586, 1770936, 350)),
        [35] = new("TO_ROFT", "43419543ED5E1C630B135A1D440445A48CE9B821660D9E4EBA27E1E1875752E4",
            "FF135EDA64689C0116E4AA374870B2269339D17D004FFA0027743169FF655EC5",
            "9382B9338F452F53D5FEB9BDBC7565CBE26B2A0C21879FED5F959FC76F849AF7",
            "DF405D6AA72B8636DA5FEA6BF97898299AFA4130E3DFF4CFFFB101135251A10A",
            35, new(1793398, 1793812, 414), new(1770004, 1770586, 582)),
        [34] = new("VERSUS_CAMEELA", "045F095B9B8D5B88AA433EB6B834EBCC1436EAE59AD559F6CD24D4BD4516FAA0",
            "A052E1F13710A0065DB033A6E71CBEC86364ED795B2C384DB465044297ED11B2",
            "336454709A6041F166B198766ED6D616E79E86DBED51780D4886A1F40491D68E",
            "7E751FFE1EE4042F1880D2D0F6F281F2529BA8555D366D4B1BEB16500379067A",
            34, new(1792972, 1793398, 426), new(1769518, 1770004, 486)),
        [33] = new("INSIDE_MOUN", "31B018E28654C240C62A1C8AF193C342A4DA5C2C48B61723739699DD9134CFD6",
            "F35EA6704DDDBCED55D1633809399A28E35013110BA663898274AC8D9FAAFED8",
            "074CDB5B4FC55EEF1F995C7DAF814CB5B3537DF4379F451011782FF448B0F5C9",
            "E2AD6C376F8595762D22A750A5AE82BEA4EB91C5699E346A586498DF745C985F",
            33, new(1792618, 1792972, 354), new(1769104, 1769518, 414)),
        [32] = new("TO_MOUN", "5B80044439EFA3C8EED4EBF7CA44910FBC4D4E961F2390119456031E924815D4",
            "B3376D3E9EC99C7C02D8DE916A0B6A1454FFEEEA3895A03F123D789BDBB1C3DC",
            "9C69FAFC043F3B5DB358CC0817FFF98A517A23754FFDBF1DF2BC9A979ABB90A6",
            "FC81368DDB9D80826FC33C0930488BC0D3143A4E04FBE128C1CE65BB269D1E51",
            27, new(1792252, 1792618, 366), new(1767134, 1767716, 582)),
        [31] = new("PACALON", "BE74117E53831FA3A68BE094ADBA5D1941B7376A57DCB8F0C2B072BAD83F9916",
            "7BA1C63E29364CBF427A28BE2792E239F6FD1B2BA792CE18B277A1F195D88D73",
            "8D45D61725DA07D837BB20031D27610A2590AD3F09687ECCE520939D539F1592",
            "BFA3BF9A8C454FF07F916EE072D473181FA506D927E121100BC9ED29AAF698C5",
            31, new(1791874, 1792252, 378), new(1768698, 1769104, 406)),
        [30] = new("VERSUS_ZALBARD", "900C3C242FFB3B9E904D502D0EF6095613485AF06573806BD34328BF43EFC012",
            "6AAD12313261BCD65D0D5EB3AF7F79016566C2E4094460FC41F726A499694A7E",
            "6781844125F4F864B375C8A389DB1EF71C7D0B3A95A69DE4A8DF83FA32A5F09D",
            "36BA53879013A08A711F4C5A98F5C93CA22D276CE5A8677A991C7F8EE8F7189E",
            30, new(1791484, 1791874, 390), new(1768394, 1768698, 304)),
        [29] = new("OUTSIDE_MITULA_SHRINE", "1CF695EC1E7A3D6FF3355BFC496D938E0693C57A685BDFDFA952F40EC0B22532",
            "ED161A5BC2277E98B298D053F6816C59991A72292B3843958EF96B9F142AAAF6",
            "72AC6A85603A2438CE3175B1524C831AE8C93C2F3889C59FDC0F0DFE52EEEBC1",
            "A5D9F795490EA716F59EAD517AB5CA6D8CF5ADB3638F8DC5D151D40BA8D2ACD7",
            29, new(1791104, 1791484, 380), new(1768052, 1768394, 342)),
        [28] = new("PANGOAT_VALLEY_BRIDGE", "91B3A7907BABB63FBEB43671D5C143942D62AC79048A95F0332A1DCF47AFADE5",
            "CA26A90BE5186B185A3D221935A3CE7FA146252FF69299A8006CD149BC1EB16C",
            "73867C18A7F5BD84B1D04A997FE7DD8E9F576E72A09AAFB19763DF9EAFB0B231",
            "B0558C246964CAEE033AA57CC9DF0205745ABD1A813F3DDA4A1FE5A25D4A3FCB",
            28, new(1790726, 1791104, 378), new(1767716, 1768052, 336)),
        [27] = new("TO_TRISTAN", "5524A4740083959FAFFACD449C56AB43C7559B478F2B1444E22E1DB317022590",
            "DCC65A61103B3F26B7046E8C9114785A99591604E9F88F62B9B89788C9F0F271",
            "9C69FAFC043F3B5DB358CC0817FFF98A517A23754FFDBF1DF2BC9A979ABB90A6",
            "24F4B50FC096E429A63253D14E375F7FB521DAC16440208F91CA481C79A431F7",
            27, new(1790336, 1790726, 390), new(1767134, 1767716, 582)),
        [44] = new("FAIRY_WOODS", "A46488081B51FBD47D7EFFD36F32CE97457C578510E1FEA2C4C40FB2E263BC21",
            "BA99C109B90237CCEAC45E6B777004600601D1B099CDEECB218215C25E81988D",
            "62932464E7AA05EA14A9B516B0AC7FD1FFDA4B28E865289ED09024165B013428",
            "3A122883FD40B9EC66BB59D9167F9BAED0EECB9EED665B5842544B0E573688FE",
            44, new(1797054, 1797552, 498), new(1773774, 1774090, 316)),
        [26] = new("OUTSIDE_KETTO", "41E12410F3431FC635C442F5AC4438960E4632AEE3FD4550A1502FBA01E74D21",
            "A13B235246A35E241D049FFCA7E1A4900C0A0C9459F4985FE1CBC5DBE1E3062F",
            "AA5DB3F94AF48A0C0E73B311386B46E908F7E89762D5F526C3D9B088314CE604",
            "389F67B5EEBDF353841BB408B2F49ACCE3E7E00AE90E7E5257FF46A8B5924F95",
            26, new(1789970, 1790336, 366), new(1766700, 1767134, 434)),
        [25] = new("NORTH_CAVE", "8D004DAEBEDFA22DCD7D36AC9FB7C154901C86B10CD8FFFFC3EA9C418312B805",
            "017FCB0E6890288A567E8159E792DC8AFE28FCD80165D384AB35348158D319EF",
            "DCDFFA6E15748F885B39C90BF4E7E25A481CE7ECF286A8A6C027E801CA955338",
            "58F9C4C6897BCFD636646D9C519FA5106DC7C94D053629A9C3CB55FB6686C326",
            25, new(1789606, 1789970, 364), new(1766342, 1766700, 358)),
        [24] = new("TO_NORTH_PARMECIA", "1E2AB9B22F74B86AC46CDD3F3CDE0FFC5BE64B56E3096C75170E01E070848E3E",
            "769BABB12A89D0862FAC7D7159C5D02892090504BB9F8AE65060A6E17880A013",
            "C7F5AE2C2E485FC6744A58CC7C508189673C55CC53DCF5CF7F326134B8E9F8C0",
            "D319B876E036CF08E1F808A25E754E48D9B33C6C6B08A966B5A5EBD9C1984EDA",
            24, new(1789228, 1789606, 378), new(1765894, 1766342, 448)),
        [23] = new("VERSUS_WILLARD", "40840EDDB1BA4F17247DC0F9EFE3CE48C6D123E8D5DAC42D6D166C7EE4EAE9D3",
            "48057252E4ECF9AA623DB7B8CE87D459287B5468983F065546BA56E36B5D5B8A",
            "D4FF2C20EF8E68E5F56F29F9CCF84DA3B9AE17CA9AE195AE7ADB7A6BA6E1478C",
            "2DC999516DF91F06D5AE6168D3EFC11750E0A5A06E4CC6E85E8E080D1F2836E0",
            23, new(1788922, 1789228, 306), new(1765588, 1765894, 306)),
        [22] = new("CHESSBOARD", "51B623B10FCDFB32EC47829D2A535054BEECCDEE2A5559E48ACFA5C33BB8CC7C",
            "DCC65E982C48AFCAFD5EFC3D191CEE7D81A39695739DA73BD6FD806DC6A902CB",
            "578F341AB1FA11B5D5DD11BD2409D1F35B15AB05BF3612AE4C4F187F26D6A4E9",
            "A7D8E6400B4EF72F56A955F18A5C723AB87A0B9865663AC5BEFFC69DB4E6ECF1",
            22, new(1788580, 1788922, 342), new(1765362, 1765588, 226)),
        [1] = new("INSIDE_ANCIENT_TOWER", PlacementExportDigest, SceneExportDigest, CompressedTerrainDigest, PlacementSourceDigest,
            1, new(1782498, 1782646, 148), new(1758020, 1758304, 284)),
        [2] = new("TO_YEEL", Placement02Digest, Scene02Digest, Terrain02Digest, Source02Digest,
            2, new(1782646, 1782772, 126), new(1758304, 1758636, 332)),
        [3] = new("TO_HAWEL_HOUSE", "67E6BE08EA40B2AEFDD78BAC46666AE9845AC16415365B039A9308593DBB35A2",
            "8E9F759345D0EC1596C9921E85020A6F3DCFD5E972B7D4D75B7427E7866457B3",
            "56B788E61D745755DCE3D331A179A33938BC5E1CBB116C505B0DF3DAA4F577AA",
            "0616BB9F25BB37A92D97C40C05A18DC0E71D109D7E9564428F8BB9E509C67402",
            3, new(1782772, 1783004, 232), new(1758636, 1758970, 334)),
        [4] = new("AMBUSHED_BY_GALAM_SOLDIERS", "774A4F283268C61B1731D2E544C5ABF1C9382487D3EFA9F37E92CF44FFDB44DA",
            "C0F6BE4E0EA9324355DD9207FBF2CE927A65064EAB0C58E904B3423A79686E06",
            "56B788E61D745755DCE3D331A179A33938BC5E1CBB116C505B0DF3DAA4F577AA",
            "79381A1FB344CB88BDB20A849AA13B4513F686C0E2E9C4CAAE5A6DD39D15CA46",
            3, new(1783004, 1783202, 198), new(1758636, 1758970, 334)),
        [5] = new("GALAM_CASTLE", "EB40C3C98971F7E1A615FBCF0F918F30FF3B3C1041D63F4274EACC97E953798A",
            "25E8E9A8010EE9861ECDC5FDA96EC53808FAA328131789846A6B012038D85331",
            "E79FE15A5C0CF652E250AE6ABF724B7B28CC4BE065777CC65C6658B8123E3D21",
            "0BED3ECCBC1F47AB44AD69F9530546B9F848BEBDE0DF35BA4F2765DBFBFB4992",
            5, new(1783202, 1783388, 186), new(1758970, 1759216, 246)),
        [6] = new("TO_GRANSEAL", "C4C2CB4FA1B2F570A148DD75F708E367F8BE0599E347F8356271C2723B2CD6A6",
            "78C9FA92257543DC796B6AE27A0BC913ADBB3A22E398B44C5C9AFC505769770E",
            "2B2EE4B36DC44B8BD3D3C59BBC12B32615A1C805DE3C109942C436290BF02C1D",
            "F758BB5DC6E1745E9ABAA386782BD21B7C4BDD4163AA5FAB1BB1E0EF8479E690",
            6, new(1783388, 1783584, 196), new(1759216, 1759612, 396)),
        [7] = new("VERSUS_DARK_SMOKES", "02A4222BA3D848A8890D69D131691E495FAA360D2C901A448C66C6C63ED6358E",
            "519A261C2E703EE43B63844030E5627E9E4018085FFEB0ABE89BB8EA1AFB0B93",
            "7A805B54EA8E9250CBB7BF6BB5260CA1D58B744CF13ABEB008DDC886EDD3A6FF",
            "D1F6A6B62CC7F6466D0E0FA059252E71DC99930CF8C146A37EC768E2671694F0",
            7, new(1783584, 1783842, 258), new(1759612, 1759940, 328)),
        [8] = new("NORTH_CLIFF", "F277127A26646C6F69660DEBDE6F3DF9168E0F1BCC4A6CB92E9ED7B616BACFB5",
            "0DD29102F6EDCDA858772104C4CF750B1C9A8DC2789E799AFAD64DF67686C043",
            "6A3C2A5DE3EAC5C13C084DE2E3D4FEDC564F7D79A758DD06117C052543F76C5C",
            "F05D2D8EF9BAFACED8876AC18615A7B62CC1E2E0B8FF86FA242329580E8E722F",
            8, new(1783842, 1784184, 342), new(1759940, 1760388, 448)),
        [9] = new("TO_RIBBLE", "B2AD1CD4BDAAE830F41C0110D188A3765F382FAACD1FFE42080FEE8991755E99",
            "35A9F844E60DD2C0438E6C97323F680E2AA081034284DA02F3B70D5BD45DB132",
            "70F8EFFF0311D01DABE00FE52DCFB79536F121DBB68654BE4D1B45600B018F15",
            "0DE52CA492E565230D1C6353EB140071A798CCB238ED86DEAAC11DB71373204B",
            9, new(1784184, 1784488, 304), new(1760388, 1760904, 516)),
        [10] = new("TO_THE_EAST", "3EBB4F6A96B1538E05A97363036D4BF2E1CFD44558C76C34BA9BBE2C06419943",
            "B4CB1158B7DDCB5575949D9CEC5E4DB89BEEEE4BF63EAE23B0C29BEECBF27199",
            "091D0B44499CFBFA6FF830304773A32F9AF311F12E675F3A27C9BADE16EFB583",
            "85718F0367A8661A26118D3587138B6DB138D81C9A850F5EB72CED0D32D8D650",
            10, new(1784488, 1784818, 330), new(1760904, 1761352, 448)),
        [11] = new("CAVE_OF_DARKNESS", "D81EDD8779DECAB42836118BC5D4302B06A21B5EDF657D48AB5FC3ECC95DB3E1",
            "9124FF832D3D023A644B7567B8B5448C170A50D2F02E223C1B9FB83F8FC352F9",
            "C5146F0B6C79E94BD2949EA6B2D29D132AA9954CFA21565A2A9A380B5C5DA529",
            "DA8DAF4989BDEC0F180200127F5EDC6003729DBA21BBD27382B2FC52CA0A129C",
            11, new(1784818, 1785136, 318), new(1761352, 1761668, 316)),
        [12] = new("MOUNT_VOLCANO", "7354E59D2F2EFC8FC40D6DC7DDF07F81BDBB05CE7B3AA3B944ACB8BCB6063BA2",
            "C8C517730F9AFDB7247BBF6232479EBBD7C864566D8782E9AD60CB75C865431B",
            "D585535E6119A6AF2A790440B58A35891113FFA134C6C6BBC778316215592305",
            "371DF1548CFB07087655117CB18B5CDEBDA7E59C634168F60E738ADAAF77DFF9",
            12, new(1785136, 1785478, 342), new(1761668, 1762024, 356)),
        [13] = new("POLCA_VILLAGE", "7537FD60C01EC3CC1007C5875BA83BA82037D3D7A13BEAC15402921EA172BC36",
            "B22B20CAF4F7D0F06A2D4B9747121054DB75002D55E772B7906F1B221213A7D4",
            "C984F95674E5C249CD2A2153DE0B664D1FAE73E72662C999E2023840D5636497",
            "E1D6CE7A043B984A9028297F79EC0EB490E3E8DDAC2714AAE34155BD0C880259",
            13, new(1785478, 1785856, 378), new(1762024, 1762414, 390)),
        [14] = new("SOUTHEAST_DESERT", "FC2CD6C57217AFAF957E47419B4AF75C5B055519B2D909BEF05CD25EF4A60910",
            "656A2F5C629253FEF13FDA2AC530E7586087BC9A590E7293021EEB71E1311EE9",
            "92FDEE833BAFA5D47D68559F2AC40C72630FED0DA4EDF5162DD61372D83669E6",
            "88ABF624F64B34E3C49F9D6630566420FE1A58145B1C4095DEB41FCB39E50954",
            14, new(1785856, 1786220, 364), new(1762414, 1762838, 424)),
        [15] = new("SHRINE_SOUTH_OF_RIBBLE", "D2733336CFC46958A72247E6B1CD8FFD2486104BBB4ED7293D9A75DC5E408EB9",
            "4084FD768894B168F371C8389BB3D27D1432393BC6D1FEBC9BF4EF815B14BF14",
            "84DAE925E9B547471D6A7E36D64CE1872E716C167BA08D7AEEF0A30B084798D0",
            "AF9F0E99DFDC802A30DB0E501CC8E48C39AE11F1039237C0DA2930FF242978D7",
            15, new(1786220, 1786586, 366), new(1762838, 1763228, 390)),
        [16] = new("VERSUS_KRAKEN", "7CC1580137B60923B348F68BCF1169E6373E434C909BDF357E41C6F515CD0A00",
            "702E05751A0C8BD42866C1AC60569F2BD5CE45D8EFB719B0BE8B2970886FBD4D",
            "1416B853925A9526BA0B3640A0C300A64C04F1034099441913351F91FB55855F",
            "73199BC27B3A9C10D56D6551E15D2C5888AD316C93B78F37925E7620505DEA76",
            16, new(1786586, 1786866, 280), new(1763228, 1763464, 236)),
        [21] = new("DEVIL_TAIL", "74CC59E9A3433C392426AA940A762C776D9212F4E3B815C3909F8F9B546D3A34",
            "0069CF33D9CD1AD33955E42EF1DBDF5971B542FEE3EA40E95CBA45D101E53006",
            "E926DEAE087B500BCBDFEEDAA214FD071D5818C41FA0E9D1F58639CA8CCC6C85",
            "35770AE36C616139DFDEE5B41A8970786DA5493613C9BB66C4F78CEE35655959",
            21, new(1788240, 1788580, 340), new(1764966, 1765362, 396)),
        [20] = new("HARPIES_POND", "5E83C6FAF898684C3388ADC2AC28BF8172BAB86FBABFA2A543CD2BEDC561A528",
            "C69F1DD1FF6509BF7967851936C75BA2E2BF21DDAB3A818320B88B5E7432CB03",
            "9180B673316AE923F23D6C7B05E97B0FD0F3E98BAE96478B2BBF2B35DF301C2F",
            "803BA374BF6E9CCFA8E6F2910B21F59DDCE0F9CB32B375693741B612DE2792B2",
            20, new(1787948, 1788240, 292), new(1764668, 1764966, 298)),
        [19] = new("OUTSIDE_ELVEN_VILLAGE", "0111423CB3C6A9C2A7125F78587520A3EE66247C9F6DEDD7FE22584EA7C488B3",
            "9D1AEEDF6D453E6E406EC3E5492377FAC5714822B45EB1E58052FBA776B3C63A",
            "46D2741DA6E7FD6B50CD287E106E1F87D451F261B3513DF13F6674539CDE209C",
            "3B5610B6CBC46CDB7FB58E50A9F2D453DEA9F6829676E202FFFD68F3BEA169FC",
            19, new(1787582, 1787948, 366), new(1764186, 1764668, 482)),
        [18] = new("VERSUS_TAROS", "AB7EB175E00A485F129074844A5EC1C91ECD773F6E976957443EAD2472FFD71E",
            "1FC65F22E36420AB504F41145882288657AB2B2DF2B949686A0283EBC0D618B0",
            "7F3B945AAFEB3DE003A5CA6F239D2B5CCE74BE0342D673FBA6170CE7F4B09EE8",
            "A08290E5BA3A1BC0C3D0B6DC03F9551E1F26781EF7CD2302E0BB5C129AD4456D",
            18, new(1787206, 1787582, 376), new(1763814, 1764186, 372)),
        [17] = new("TO_TAROS_SHRINE", "38E7B10E18829CA66EF7A9C9B76324F83F00A24B28B62E6C04A9A8F9EC9B4C5A",
            "7A086FBF98D33B33EFBD9A38291E3FF19C09CAF16440B17CCC03C240D660F93E",
            "97B6C6425F02D1EADD590622E0B3284046B1E2D61137C472A46EBA3577044206",
            "1D1BC1822293184E30B3F24E780204E62260B9F8FCD6988B21718C61106E22B4",
            17, new(1786866, 1787206, 340), new(1763464, 1763814, 350)),
    };
    internal static int RegisteredCount => Pins.Count;
    private static EncounterPin Pin(int id) => Pins.TryGetValue(id, out var pin) ? pin
        : throw Invalid("battle", "The selected encounter is not admitted.");

    internal static byte[] ReadInput(string path, string digest, string field, int? expectedLength = null, int maximumLength = 65536) =>
        ReadInput(path, [digest], field, expectedLength, maximumLength);

    private static byte[] ReadInput(string path, IEnumerable<string> digests, string field, int? expectedLength, int maximumLength)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            Require(stream.Length > 0 && stream.Length <= maximumLength && (expectedLength is null || stream.Length == expectedLength), field, "The selected input length is invalid.");
            byte[] bytes = new byte[(int)stream.Length]; stream.ReadExactly(bytes);
            string actual = Convert.ToHexString(SHA256.HashData(bytes));
            Require(digests.Contains(actual, StringComparer.Ordinal), field, "The fixed selected input identity drifted.");
            return bytes;
        }
        catch (IOException) { throw Invalid(field, "The required private encounter input is unavailable."); }
        catch (UnauthorizedAccessException) { throw Invalid(field, "The required private encounter input cannot be read."); }
    }

    private static EncounterSource Source(JsonElement source, bool terrain)
    {
        string path = terrain ? "terrainSourcePath" : "sourcePath", hash = terrain ? "terrainSourceSha256" : "sourceSha256";
        Properties(source, "provenance", "repository", "commit", path, hash);
        string commit = Text(source, "commit");
        Require(commit.Length == 40 && commit.All(Uri.IsHexDigit), "provenance.commit", "A complete source revision is required.");
        return new(Text(source, "repository"), commit, Text(source, path), Digest(source, hash));
    }
    private static EncounterIdentity Battle(JsonElement battle)
    { Properties(battle, "battle", "id", "code"); return new(Byte(battle, "id"), Text(battle, "code")); }
    private static EncounterRange Range(JsonElement range, string field)
    {
        Properties(range, field, "start", "endExclusive", "lengthBytes");
        int start = Number(range, "start", 0, int.MaxValue, field), end = Number(range, "endExclusive", start, int.MaxValue, field);
        int length = Number(range, "lengthBytes", 1, int.MaxValue, field);
        Require(end - start == length, field, "Range endpoints and length must agree."); return new(start, end, length);
    }
    private static string Digest(JsonElement parent, string key)
    { string value = Text(parent, key); Require(value.Length == 64 && value.All(Uri.IsHexDigit), key, "A complete SHA256 identity is required."); return value; }
    private static void Properties(JsonElement value, string field, params string[] required)
    {
        Require(value.ValueKind == JsonValueKind.Object, field, "An object is required.");
        var names = value.EnumerateObject().Select(property => property.Name).ToArray();
        Require(names.Length == required.Length && names.Distinct(StringComparer.Ordinal).Count() == names.Length &&
            names.ToHashSet(StringComparer.Ordinal).SetEquals(required), field, "The closed schema properties are invalid.");
    }
    private static JsonElement Array(JsonElement parent, string key, int count)
    { var value = parent.GetProperty(key); Require(value.ValueKind == JsonValueKind.Array && value.GetArrayLength() == count, key, "The array must match its declared count."); return value; }
    private static string Text(JsonElement parent, string key)
    { var value = parent.GetProperty(key); Require(value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString()), key, "A nonempty string is required."); return value.GetString()!; }
    private static bool Boolean(JsonElement parent, string key)
    { var value = parent.GetProperty(key); Require(value.ValueKind is JsonValueKind.True or JsonValueKind.False, "scene.selection", "A boolean is required."); return value.GetBoolean(); }
    private static int Number(JsonElement parent, string key, int minimum, int maximum, string field)
    { var value = parent.GetProperty(key); if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out int number) || number < minimum || number > maximum) throw Invalid(field, "The numeric value is invalid."); return number; }
    private static byte Byte(JsonElement parent, string key) => ByteValue(parent.GetProperty(key), key);
    private static byte ByteValue(JsonElement value, string field) => value.ValueKind == JsonValueKind.Number && value.TryGetByte(out byte result)
        ? result : throw Invalid(field, "An unsigned byte is required.");
    private static EncounterPoint Position(JsonElement point) => new(Byte(point, "x"), Byte(point, "y"));
    private static int Cross(EncounterPoint a, EncounterPoint b, EncounterPoint c) => (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
    private static void Require(bool condition, string field, string message) { if (!condition) throw Invalid(field, message); }
    private static EncounterReadException Invalid(string field, string message) => new(new(field, message));
    internal sealed class EncounterReadException(BattleEncounterDiagnostic diagnostic) : Exception
    { internal BattleEncounterDiagnostic Diagnostic { get; } = diagnostic; }
}
