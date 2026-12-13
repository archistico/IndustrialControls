using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Demo;

public sealed partial class MainWindow
{
    private void InitializeCounters()
    {
        var baseline = new CounterSnapshot(new(9007199254740993m), new(123m));
        CounterHours.Data = new(new(CounterSnapshot.HoursFromElapsed(TimeSpan.FromMinutes(152922), 1)), default);
        CounterTotal.Data = baseline;
        CounterPartial.Data = baseline;
        CounterOverflow.Data = new(new(10000m), default);
        CounterPrecision.Data = new(new(12.34m), default);
        CounterZero.Data = new(new(0m), default);
        CounterSnapshot? pending = null;
        CounterPartial.ResetRequested += (_, e) =>
        {
            pending = e.Observation;
            CounterConfirm.IsEnabled = true;
            CounterRequestLog.Text = "REQUEST RECEIVED / WAITING FOR HOST";
        };
        CounterConfirm.Click += (_, _) =>
        {
            // Demo host policy: confirm only the observation requested and while authorized.
            if (pending is not null && ReferenceEquals(pending, CounterPartial.Data) && CounterPartial.IsResetAuthorized)
            {
                var next = pending with { Partial = new CounterReading(0m) };
                CounterPartial.Data = next;
                CounterTotal.Data = next;
                CounterRequestLog.Text = "HOST CONFIRMED / TOTAL UNCHANGED";
            }
            else CounterRequestLog.Text = "HOST REJECTED REQUEST";
            pending = null;
            CounterConfirm.IsEnabled = false;
        };
        CounterRestore.Click += (_, _) =>
        {
            pending = null;
            CounterConfirm.IsEnabled = false;
            CounterPartial.Data = baseline;
            CounterTotal.Data = baseline;
            CounterRequestLog.Text = "HOST DATA RESTORED";
        };
        CounterLock.Click += (_, _) => CounterPartial.IsResetAuthorized = !CounterPartial.IsResetAuthorized;
    }
}
