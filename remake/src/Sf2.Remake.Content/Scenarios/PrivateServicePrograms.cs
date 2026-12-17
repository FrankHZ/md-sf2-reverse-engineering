using Sf2.Remake.Application.Content.Scenarios;
using static Sf2.Remake.Content.Scenarios.ScenarioJson;

namespace Sf2.Remake.Content.Scenarios;

// Private exports encode the native menu calls with their terms. Keep every original
// instruction address valid and let the ordinary program interpreter run the native entry.
internal static class PrivateServicePrograms
{
    internal static void Bind(List<StoryProgram> programs, IReadOnlyDictionary<int, string> texts)
    {
        var ids = programs.Select(program => program.Id).ToHashSet(StringComparer.Ordinal);
        int callerCount = programs.Count;
        for (int p = 0; p < callerCount; p++)
        {
            var caller = programs[p];
            if (!caller.Instructions.Any(op => op is OpenChurch or OpenShop or OpenCaravan or OpenSmith)) continue;
            var instructions = caller.Instructions.ToArray();
            for (int i = 0; i < instructions.Length; i++)
            {
                var service = instructions[i];
                if (service is not (OpenChurch or OpenShop or OpenCaravan or OpenSmith)) continue;
                int text = service switch { OpenCaravan => 2, OpenChurch => 110, OpenSmith => 194, _ => 158 };
                string id = $"{caller.Id}-service-{i}";
                Require(texts.ContainsKey(text) && ids.Add(id), "service-entry-binding", "world.programs");
                if (service is OpenCaravan)
                {
                    Require(texts.ContainsKey(10), "service-exit-binding", "world.programs");
                    string portrait = id + "-portrait";
                    Require(ids.Add(portrait), "service-portrait-binding", "world.programs");
                    programs.Add(new(portrait, [new BranchFlag(70, true, new(portrait, 3)),
                        new OpenServicePortrait(11), new ReturnProgram(),
                        new OpenServicePortrait(31), new ReturnProgram()], caller.Source, caller.EntitiesRunning));
                    programs.Add(new(id, [new CallProgram(new(portrait, 0)),
                        new ShowText(TextDisplayMode.Single, null, WaitForAcknowledgement: false, ExplicitWindows: true, TextId: 2),
                        new CloseText(), new ClosePortrait(), service, new CallProgram(new(portrait, 0)),
                        new ShowText(TextDisplayMode.Single, null, WaitForAcknowledgement: false, ExplicitWindows: true, TextId: 10),
                        new CloseText(), new ClosePortrait(), new ReturnProgram()], caller.Source, caller.EntitiesRunning));
                    instructions[i] = new CallProgram(new(id, 0));
                    continue;
                }
                List<StoryInstruction> body = [];
                Speak(text);
                body.Add(service);
                if (service is OpenSmith) Speak(198);
                body.Add(new ReturnProgram());
                programs.Add(new(id, body, caller.Source, caller.EntitiesRunning));

                void Speak(int message)
                {
                    body.Add(new OpenPortrait(null, UseEventSpeaker: true));
                    body.Add(new ShowText(TextDisplayMode.Single, null, UseEventSpeaker: true,
                        WaitForAcknowledgement: false, ExplicitWindows: true, TextId: message));
                    body.Add(new CloseText());
                    body.Add(new ClosePortrait());
                }
                instructions[i] = new CallProgram(new(id, 0));
            }
            programs[p] = new(caller.Id, instructions, caller.Source, caller.EntitiesRunning);
        }
    }
}
