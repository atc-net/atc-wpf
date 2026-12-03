namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for software development: git branches and merges, a package, an API, a breakpoint, debugger steps, a pipeline, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class DevelopmentIcons
{
    /// <summary>Gets a version-control branch: a side line leaving the main line.</summary>
    public static Geometry GitBranch { get; } = IconGeometries.Create("M7,3 A2,2 0 1 1 6.99,3 Z M7,17 A2,2 0 1 1 6.99,17 Z M17,5 A2,2 0 1 1 16.99,5 Z M7,7 V17 M17,9 C17,13 7,12 7,17");

    /// <summary>Gets a version-control commit: a node on a line.</summary>
    public static Geometry GitCommit { get; } = IconGeometries.Create("M12,8.5 A3.5,3.5 0 1 1 11.99,8.5 Z M3,12 H8.5 M15.5,12 H21");

    /// <summary>Gets a version-control merge: a side line joining the main line.</summary>
    public static Geometry GitMerge { get; } = IconGeometries.Create("M7,3 A2,2 0 1 1 6.99,3 Z M7,17 A2,2 0 1 1 6.99,17 Z M17,13 A2,2 0 1 1 16.99,13 Z M7,7 V17 M7,7 C7,12 10,15 15,15");

    /// <summary>Gets a pull request: a branch with an arrow back to the main line.</summary>
    public static Geometry GitPullRequest { get; } = IconGeometries.Create("M6,3 A2,2 0 1 1 5.99,3 Z M6,17 A2,2 0 1 1 5.99,17 Z M18,17 A2,2 0 1 1 17.99,17 Z M6,7 V17 M18,17 V10 A3,3 0 0 0 15,7 H10 M12.5,4.5 L10,7 L12.5,9.5");

    /// <summary>Gets a closed pull request: the branch crossed out at the top.</summary>
    public static Geometry GitPullRequestClosed { get; } = IconGeometries.Create("M6,3 A2,2 0 1 1 5.99,3 Z M6,17 A2,2 0 1 1 5.99,17 Z M18,17 A2,2 0 1 1 17.99,17 Z M6,7 V17 M18,17 V12 M15.5,4 L20.5,9 M20.5,4 L15.5,9");

    /// <summary>Gets a fork: two lines joining into one.</summary>
    public static Geometry GitFork { get; } = IconGeometries.Create("M6,3 A2,2 0 1 1 5.99,3 Z M18,3 A2,2 0 1 1 17.99,3 Z M12,17 A2,2 0 1 1 11.99,17 Z M6,7 V9 A3,3 0 0 0 9,12 H15 A3,3 0 0 0 18,9 V7 M12,12 V17");

    /// <summary>Gets a comparison of two branches: arrows crossing between two nodes.</summary>
    public static Geometry GitCompare { get; } = IconGeometries.Create("M6,4 A2,2 0 1 1 5.99,4 Z M18,16 A2,2 0 1 1 17.99,16 Z M6,8 V15 A3,3 0 0 0 9,18 H13 M11,16 L13,18 L11,20 M18,16 V9 A3,3 0 0 0 15,6 H11 M13,4 L11,6 L13,8");

    /// <summary>Gets a software container: a ribbed shipping container.</summary>
    public static Geometry Container { get; } = IconGeometries.Create("M3,6 H21 V18 H3 Z M7,9 V15 M10.5,9 V15 M13.5,9 V15 M17,9 V15");

    /// <summary>Gets a lambda (anonymous or serverless function).</summary>
    public static Geometry Lambda { get; } = IconGeometries.Create("M6,4 H8.5 L17,20 H19 M12.6,11.5 L6,20");

    /// <summary>Gets a variable: an x in round brackets.</summary>
    public static Geometry Variable { get; } = IconGeometries.Create("M7,4 C4,8 4,16 7,20 M17,4 C20,8 20,16 17,20 M9.5,9 L14.5,15 M14.5,9 L9.5,15");

    /// <summary>Gets a function: an italic f.</summary>
    public static Geometry Function { get; } = IconGeometries.Create("M17,4.5 C15,3 12.5,3.5 12,6.5 L10,17.5 C9.5,20.5 7,21 5,19.5 M8,10 H15");

    /// <summary>Gets an array: square brackets.</summary>
    public static Geometry Array { get; } = IconGeometries.Create("M9,4 H5 V20 H9 M15,4 H19 V20 H15 M12,12 H12.1");

    /// <summary>Gets a class: a box in three compartments (UML).</summary>
    public static Geometry Class { get; } = IconGeometries.Create("M5,3 H19 V21 H5 Z M5,8 H19 M5,14 H19");

    /// <summary>Gets an interface: a lollipop (UML).</summary>
    public static Geometry Interface { get; } = IconGeometries.Create("M17,8.5 A3.5,3.5 0 1 1 16.99,8.5 Z M3,12 H13.5");

    /// <summary>Gets a breakpoint: a dot beside a code gutter.</summary>
    public static Geometry Breakpoint { get; } = IconGeometries.Create("M14,7 A5,5 0 1 1 13.99,7 Z M4,3 V21");

    /// <summary>Gets a breakpoint crossed out.</summary>
    public static Geometry BreakpointOff { get; } = IconGeometries.Create("M14,7 A5,5 0 1 1 13.99,7 Z M4,8 V21 M3,3 L21,21");

    /// <summary>Gets a debugger step over: an arc over a statement.</summary>
    public static Geometry StepOver { get; } = IconGeometries.Create("M12,16 A2,2 0 1 1 11.99,16 Z M4,13 A8,8 0 0 1 19.5,11 M20.5,7 L19.5,11 L15.5,10");

    /// <summary>Gets a debugger step into: an arrow down to a statement.</summary>
    public static Geometry StepInto { get; } = IconGeometries.Create("M12,16 A2,2 0 1 1 11.99,16 Z M12,3 V12 M8.5,8.5 L12,12 L15.5,8.5");

    /// <summary>Gets a debugger step out: an arrow up from a statement.</summary>
    public static Geometry StepOut { get; } = IconGeometries.Create("M12,16 A2,2 0 1 1 11.99,16 Z M12,13 V3 M8.5,6.5 L12,3 L15.5,6.5");

    /// <summary>Gets a debugger continue: a bar and a play triangle.</summary>
    public static Geometry Continue { get; } = IconGeometries.Create("M5,5 V19 M10,5 L19,12 L10,19 Z");

    /// <summary>Gets a deployment: an arrow down into a server.</summary>
    public static Geometry Deploy { get; } = IconGeometries.Create("M4,14 H20 V21 H4 Z M7.5,17.5 H7.6 M12,3 V10 M8.5,6.5 L12,10 L15.5,6.5");

    /// <summary>Gets a passed test: a flask with a check.</summary>
    public static Geometry TestPass { get; } = IconGeometries.Create("M9,3 H15 M10,3 V9 L5,19 A1,1 0 0 0 6,21 H18 A1,1 0 0 0 19,19 L14,9 V3 M9.5,16 L11.5,18 L15,14.5");

    /// <summary>Gets a failed test: a flask with a cross.</summary>
    public static Geometry TestFail { get; } = IconGeometries.Create("M9,3 H15 M10,3 V9 L5,19 A1,1 0 0 0 6,21 H18 A1,1 0 0 0 19,19 L14,9 V3 M10,14 L14,18 M14,14 L10,18");

    /// <summary>Gets code coverage: a partly filled bar.</summary>
    public static Geometry Coverage { get; } = IconGeometries.Create("M3,8 H21 V16 H3 Z M6.5,12 H13");

    /// <summary>Gets a build pipeline: stages joined in a row.</summary>
    public static Geometry Pipeline { get; } = IconGeometries.Create("M2,9 H7 V15 H2 Z M9.5,9 H14.5 V15 H9.5 Z M17,9 H22 V15 H17 Z M7,12 H9.5 M14.5,12 H17");

    /// <summary>Gets a workflow: two steps joined by a connector.</summary>
    public static Geometry Workflow { get; } = IconGeometries.Create("M3,3 H10 V10 H3 Z M14,14 H21 V21 H14 Z M10,6.5 H14 A3.5,3.5 0 0 1 17.5,10 V14");

    /// <summary>Gets an issue: a dot in a ring.</summary>
    public static Geometry Issue { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,12 H12.1");

    /// <summary>Gets a milestone: a signpost.</summary>
    public static Geometry Milestone { get; } = IconGeometries.Create("M12,2 V4 M12,10 V21 M8,21 H16 M5,4 H16 L19,7 L16,10 H5 Z");

    /// <summary>Gets a webhook: three hooked nodes.</summary>
    public static Geometry Webhook { get; } = IconGeometries.Create("M12,3.5 A2.5,2.5 0 1 1 11.99,3.5 Z M6,14.5 A2.5,2.5 0 1 1 5.99,14.5 Z M18,14.5 A2.5,2.5 0 1 1 17.99,14.5 Z M10.5,8 L7,14.5 M13.5,8 L17,14.5 M8.5,17 H15.5");

    /// <summary>Gets versions: stacked cards.</summary>
    public static Geometry Versions { get; } = IconGeometries.Create("M9,4 H20 V20 H9 Z M6,6 V18 M3,8 V16");

    /// <summary>Gets a string value: an a in quotation marks.</summary>
    public static Geometry StringValue { get; } = IconGeometries.Create("M4,4 L3.5,8 M7,4 L6.5,8 M17.5,4 L17,8 M20.5,4 L20,8 M10.5,12 A3.5,3.5 0 1 1 10.49,12 Z M14,12 V19");

    /// <summary>Gets a null value: the empty-set sign.</summary>
    public static Geometry NullValue { get; } = IconGeometries.Create("M12,5.5 A6.5,6.5 0 1 1 11.99,5.5 Z M7,21 L17,3");

    /// <summary>Gets an API: a node with connections between angle brackets.</summary>
    public static Geometry Api { get; } = IconGeometries.Create("M7,7 L2,12 L7,17 M17,7 L22,12 L17,17 M12,9.5 A2.5,2.5 0 1 1 11.99,9.5 Z M12,3 V9.5 M12,14.5 V21");

    /// <summary>Gets an assembly or library: a puzzle piece in a box.</summary>
    public static Geometry Assembly { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M7,9 H10 A2,2 0 1 1 14,9 H17 V12 A2,2 0 1 1 17,16 V18 H7 Z");

    /// <summary>Gets a dry run: a play sign in a dashed circle.</summary>
    public static Geometry DryRun { get; } = IconGeometries.Create("M12.78,3.03 A9,9 0 0 1 16.47,4.19 M18.89,6.21 A9,9 0 0 1 20.68,9.63 M20.97,12.78 A9,9 0 0 1 19.81,16.47 M17.79,18.89 A9,9 0 0 1 14.37,20.68 M11.22,20.97 A9,9 0 0 1 7.53,19.81 M5.11,17.79 A9,9 0 0 1 3.32,14.37 M3.03,11.22 A9,9 0 0 1 4.19,7.53 M6.21,5.11 A9,9 0 0 1 9.63,3.32 M10,8.5 V15.5 L16,12 Z");

    /// <summary>Gets a lightning bolt in a circle (an automation trigger).</summary>
    public static Geometry Trigger { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M13,6.5 L9,12.5 H12.5 L11,17.5 L15,11.5 H11.5 L13,6.5");

    /// <summary>Gets a decision diamond with an input and two outputs (a condition).</summary>
    public static Geometry Condition { get; } = IconGeometries.Create("M12,2 V6 M12,6 L18,12 L12,18 L6,12 Z M18,12 H22 M12,18 V22");

    /// <summary>Gets a branch where one path ends in a check mark (an if/then rule).</summary>
    public static Geometry Rule { get; } = IconGeometries.Create("M3,12 H7 L11,7 H13 M7,12 L11,17 H21 M15,7 L17,9 L21,4.5");

    /// <summary>Gets a counter box with a number window and a plus button.</summary>
    public static Geometry Counter { get; } = IconGeometries.Create("M2,6 H22 V18 H2 Z M9,9.5 V14.5 M7.5,10.5 L9,9.5 M18,9.5 V14.5 M15.5,12 H20.5");

    /// <summary>Gets an eye with a clock (a watchdog timer).</summary>
    public static Geometry Watchdog { get; } = IconGeometries.Create("M2,9 Q9,2 16,9 Q9,16 2,9 Z M9,7.2 A1.8,1.8 0 1 1 8.99,7.2 Z M17.5,13 A4.5,4.5 0 1 1 17.49,13 Z M17.5,15.5 V17.5 L19,18.5");

    /// <summary>Gets three steps joined by arrows, one after the other (a sequence).</summary>
    public static Geometry Sequence { get; } = IconGeometries.Create("M4,4 A2,2 0 1 1 3.99,4 Z M12,10 A2,2 0 1 1 11.99,10 Z M20,16 A2,2 0 1 1 19.99,16 Z M4,9 V12 H8 M6.5,10.5 L8,12 L6.5,13.5 M12,15 V18 H16 M14.5,16.5 L16,18 L14.5,19.5");

    /// <summary>Gets the binary digits 1 0 1 (binary data, bytes).</summary>
    public static Geometry Binary { get; } = IconGeometries.Create("M4,7.5 L5.5,6 V18 M9.5,9 A2.5,2.5 0 0 1 14.5,9 V15 A2.5,2.5 0 0 1 9.5,15 Z M17,7.5 L18.5,6 V18");
}