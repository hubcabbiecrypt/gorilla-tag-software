using System;
using System.Collections.Generic;
using System.Linq;

namespace gorillatagsoftware;

public static class BuildInfo
{
    public const string Version = "xrc8-2f9365";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// 3p8v-67f1
