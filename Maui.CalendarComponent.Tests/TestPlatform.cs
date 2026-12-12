using System;
using Microsoft.Maui.Dispatching;

namespace Maui.CalendarComponent.Tests
{
    /// <summary>
    /// Minimal headless platform so controls can be created outside of a device:
    /// UI-thread work is executed synchronously.
    /// </summary>
    public static class TestPlatform
    {
        public static void Init()
        {
            DispatcherProvider.SetCurrent(new SyncDispatcherProvider());
        }

        private sealed class SyncDispatcherProvider : IDispatcherProvider
        {
            private static readonly IDispatcher Dispatcher = new SyncDispatcher();

            public IDispatcher GetForCurrentThread() => Dispatcher;
        }

        private sealed class SyncDispatcher : IDispatcher
        {
            public bool IsDispatchRequired => false;

            public bool Dispatch(Action action)
            {
                action();
                return true;
            }

            public bool DispatchDelayed(TimeSpan delay, Action action)
            {
                action();
                return true;
            }

            public IDispatcherTimer CreateTimer() => throw new NotSupportedException();
        }
    }
}
