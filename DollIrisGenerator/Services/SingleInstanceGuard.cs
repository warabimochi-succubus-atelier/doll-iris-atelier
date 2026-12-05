using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace DollIrisGenerator.Services
{
    /// <summary>
    /// Keeps the desktop app to one window per Windows user session. Two copies would each hold their own
    /// favorites, added presets and print sheet in memory and write the whole list on every change, so one
    /// copy's changes would overwrite the other's. A second launch instead brings the running window forward.
    /// </summary>
    public sealed class SingleInstanceGuard : IDisposable
    {
        // "Local\": per Windows session, like the AppData folder the saved files live in
        private const string MutexName = @"Local\DollIrisAtelier.SingleInstance";
        private const string ActivateEventName = @"Local\DollIrisAtelier.Activate";

        private const int AsfwAny = -1;

        private readonly Mutex _mutex;
        private readonly EventWaitHandle _activateEvent;
        private RegisteredWaitHandle? _activateWait;

        private SingleInstanceGuard(Mutex mutex, EventWaitHandle activateEvent)
        {
            _mutex = mutex;
            _activateEvent = activateEvent;
        }

        /// <summary>
        /// Claims the single place for this app. When another copy already holds it, asks that copy to come
        /// forward and returns null: the caller should then exit without showing a window.
        /// </summary>
        public static SingleInstanceGuard? TryAcquire()
        {
            var mutex = new Mutex(initiallyOwned: true, MutexName, out bool createdNew);
            var activateEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ActivateEventName);
            if (createdNew) return new SingleInstanceGuard(mutex, activateEvent);

            // This process was just launched by the user, so it may hand the foreground to the running copy
            AllowSetForegroundWindow(AsfwAny);
            activateEvent.Set();
            activateEvent.Dispose();
            mutex.Dispose();
            return null;
        }

        /// <summary>Calls <paramref name="onActivate"/> (on a pool thread) each time another launch asks this copy to come forward.</summary>
        public void ListenForActivation(Action onActivate)
        {
            _activateWait = ThreadPool.RegisterWaitForSingleObject(
                _activateEvent, (_, _) => onActivate(), null, Timeout.Infinite, executeOnlyOnce: false);
        }

        public void Dispose()
        {
            _activateWait?.Unregister(null);
            _activateEvent.Dispose();
            try { _mutex.ReleaseMutex(); } catch (ApplicationException) { /* not owned by this thread */ }
            _mutex.Dispose();
        }

        [DllImport("user32.dll")]
        private static extern bool AllowSetForegroundWindow(int dwProcessId);
    }
}
