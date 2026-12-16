using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("IndustrialControls.Avalonia.Tests")]

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow
{
    // Select the outer tab and wait for its presenter before selecting an inner tab.
    // A TabItem's Content can exist before it is attached to the live visual tree.
    internal IndustrialPanel ShowStackLightCatalogPage()
    {
        var family = Catalog.Items.OfType<TabItem>().Single(t => Equals(t.Header, "LAMPS & LED"));
        var sections = (TabControl)family.Content!;
        SelectAndRealize(Catalog, family, sections);

        var page = sections.Items.OfType<TabItem>().Single(t => Equals(t.Header, "Signal towers"));
        var viewer = (ScrollViewer)page.Content!;
        SelectAndRealize(sections, page, viewer);

        var stack = (StackPanel)viewer.Content!;
        var panel = stack.Children.OfType<IndustrialPanel>().Single(p => p.Name == "StackLightDemoPanel");
        for (var pass = 0; pass < 4; pass++)
        {
            Dispatcher.UIThread.RunJobs();
            UpdateLayout();
            if (IsRealized(panel) && panel.GetVisualDescendants().OfType<StackLight>().Count() == 3)
                return panel;
        }
        throw new InvalidOperationException($"Signal towers panel was not realized: " +
            $"family={((TabItem?)Catalog.SelectedItem)?.Header}, page={((TabItem?)sections.SelectedItem)?.Header}, " +
            $"panelAttached={panel.GetVisualAncestors().Contains(this)}, panelVisible={panel.IsEffectivelyVisible}, " +
            $"panelBounds={panel.Bounds}, towers={panel.GetVisualDescendants().OfType<StackLight>().Count()}.");
    }

    internal IndustrialPanel ShowEquipmentCatalogPage()
    {
        var family = Catalog.Items.OfType<TabItem>().Single(t => Equals(t.Header, "DIAGNOSTICS"));
        var sections = (TabControl)family.Content!;
        SelectAndRealize(Catalog, family, sections);
        var page = sections.Items.OfType<TabItem>().Single(t => Equals(t.Header, "Equipment"));
        var viewer = (ScrollViewer)page.Content!;
        SelectAndRealize(sections, page, viewer);
        var stack = (StackPanel)viewer.Content!;
        var panel = stack.Children.OfType<IndustrialPanel>().Single(p => p.Name == "EquipmentDemoPanel");
        for (var pass = 0; pass < 4; pass++)
        {
            Dispatcher.UIThread.RunJobs();
            UpdateLayout();
            if (IsRealized(panel) && panel.GetVisualDescendants().OfType<EquipmentIndicator>().Count() == 3)
                return panel;
        }
        throw new InvalidOperationException($"Equipment panel was not realized: bounds={panel.Bounds}, " +
            $"attached={panel.GetVisualAncestors().Contains(this)}, visible={panel.IsEffectivelyVisible}, " +
            $"indicators={panel.GetVisualDescendants().OfType<EquipmentIndicator>().Count()}.");
    }

    internal IndustrialPanel ShowCrtCatalogPage()
    {
        var family = Catalog.Items.OfType<TabItem>().Single(t => Equals(t.Header, "DIAGNOSTICS"));
        var sections = (TabControl)family.Content!;
        SelectAndRealize(Catalog, family, sections);
        var page = sections.Items.OfType<TabItem>().Single(t => Equals(t.Header, "CRT terminal"));
        var viewer = (ScrollViewer)page.Content!;
        SelectAndRealize(sections, page, viewer);
        var panel = ((StackPanel)viewer.Content!).Children.OfType<IndustrialPanel>().Single(p => p.Name == "CrtDemoPanel");
        for (var pass = 0; pass < 4; pass++)
        {
            Dispatcher.UIThread.RunJobs(); UpdateLayout();
            if (IsRealized(panel) && panel.GetVisualDescendants().OfType<CrtTerminal>().Count() == 1) return panel;
        }
        throw new InvalidOperationException($"CRT panel not realized: bounds={panel.Bounds}, attached={panel.GetVisualAncestors().Contains(this)}.");
    }

    private void SelectAndRealize(TabControl tabs, TabItem item, Control content)
    {
        // Bounded dispatcher/layout passes, without sleeps or replacing the live content.
        for (var pass = 0; pass < 4; pass++)
        {
            tabs.ApplyTemplate();
            if (!ReferenceEquals(tabs.SelectedItem, item))
                tabs.SelectedItem = item;
            Dispatcher.UIThread.RunJobs();
            UpdateLayout();
            if (ReferenceEquals(tabs.SelectedItem, item) && IsRealized(content))
                return;
        }
        // Distinguish missing theme/container from selected content not hosted by its presenter.
        var presenters = tabs.GetVisualDescendants().OfType<ContentPresenter>()
            .Where(p => ReferenceEquals(p.TemplatedParent, tabs))
            .Select(p => $"{p.Name}:content={p.Content?.GetType().Name ?? "null"}," +
                $"matches={ReferenceEquals(p.Content, content)},visible={p.IsEffectivelyVisible},bounds={p.Bounds}");
        throw new InvalidOperationException($"Catalog tab '{item.Header}' did not realize its content: " +
            $"selected={((TabItem?)tabs.SelectedItem)?.Header}, tabsAttached={tabs.GetVisualAncestors().Contains(this)}, " +
            $"contentAttached={content.GetVisualAncestors().Contains(this)}, " +
            $"contentVisible={content.IsEffectivelyVisible}, contentBounds={content.Bounds}, " +
            $"tabsBounds={tabs.Bounds}, template={tabs.Template is not null}, " +
            $"selectedContentMatches={ReferenceEquals(tabs.SelectedContent, content)}, " +
            $"headerContainers={tabs.GetVisualDescendants().OfType<TabItem>().Count(t => tabs.Items.Contains(t))}, " +
            $"presenters=[{string.Join("; ", presenters)}].");
    }

    private bool IsRealized(Control control) => control.IsEffectivelyVisible &&
        control.Bounds.Width > 0 && control.Bounds.Height > 0 &&
        control.GetVisualAncestors().Contains(this);
}
