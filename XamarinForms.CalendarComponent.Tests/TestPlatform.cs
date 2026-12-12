using System;
#if XF
using Xamarin.Forms.Mocks;
#else
using Microsoft.Maui.Dispatching;
#endif

namespace XamarinForms.CalendarComponent.Tests
{
    /// <summary>
    /// Minimal headless platform so controls can be created outside of a device:
    /// UI-thread work is executed synchronously.
    /// </summary>
    public static class TestPlatform
    {
        public static void Init()
        {
#if XF
            MockForms.Init();
#else
            DispatcherProvider.SetCurrent(new SyncDispatcherProvider());
#endif
        }

#if !XF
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
#endif
    }
}
