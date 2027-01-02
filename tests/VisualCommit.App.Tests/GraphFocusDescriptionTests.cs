using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using VisualCommit.App.Controls;
using VisualCommit.App.ViewModels.Graph;
using VisualCommit.Core;
using VisualCommit.Testing.Headless;
using Xunit;
using static VisualCommit.App.Tests.CommitGraphControlTests;

namespace VisualCommit.App.Tests;

/// <summary>
/// The failure message of the tests' graph-focus helpers names the row the graph exposes
/// (docs/phase-8a-design.md 15.1.6, <c>ShellDriver.DescribeGraphFocus</c>): the working-changes row,
/// the focus commit's row while several rows are selected, the selected row. On a bare graph with the
/// focus elsewhere, so that the rows package's redirect of the focus changes nothing here; the entry
/// row (D481), which only that package exposes, is not reached on the contract.
/// </summary>
public sealed class GraphFocusDescriptionTests
{
    [AvaloniaFact]
    public void The_description_names_the_exposed_row_the_focus_row_of_several_and_changes_nothing()
    {
        var data = Linear(6);
        var graph = new CommitGraphControl { Data = data, Dates = new DateDisplay(TimeZoneInfo.Utc) };
        var window = new Window { Width = 440, Height = 558, Content = graph };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            graph.SelectedIndex = 3;
            Assert.Contains($"a row exposed (commit row 3, {data.CommitAt(3).Sha[..7]}), selected", ShellDriver.DescribeGraphFocus(graph), StringComparison.Ordinal);

            // Several selected: SelectedIndex is -1, and the graph exposes the focus commit's row.
            var selection = new GraphSelection([data.CommitAt(1).Sha, data.CommitAt(2).Sha, data.CommitAt(4).Sha], anchor: data.CommitAt(1).Sha, focus: data.CommitAt(4).Sha);
            graph.SelectedIndex = -1;
            graph.Selection = selection;
            Dispatcher.UIThread.RunJobs();
            Assert.True(graph.ExposesRow);
            var several = ShellDriver.DescribeGraphFocus(graph);
            Assert.Contains($"a row exposed (commit row 4, {data.CommitAt(4).Sha[..7]}, the focus row of 3 selected rows), selected", several, StringComparison.Ordinal);
            Assert.DoesNotContain("index -1", several, StringComparison.Ordinal);

            // Read only: the message changed nothing of the graph.
            Assert.Same(selection, graph.Selection);
            Assert.Equal(-1, graph.SelectedIndex);
            Assert.Equal(GraphFocus.Elsewhere, ShellDriver.GraphFocusOf(graph));

            graph.Selection = GraphSelection.Empty;
            graph.ShowsWorkingRow = true;
            graph.IsWorkingRowSelected = true;
            Assert.Contains("a row exposed (the working-changes row), selected", ShellDriver.DescribeGraphFocus(graph), StringComparison.Ordinal);
        }
        finally
        {
            window.Close();
        }
    }
}
