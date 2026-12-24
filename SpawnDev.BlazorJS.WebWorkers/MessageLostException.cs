namespace SpawnDev.BlazorJS.WebWorkers
{
    /// <summary>
    /// A call to another instance (worker, window) or its answer was lost: the browser could not read the message there ("messageerror"). The call may have run or not, so it is not repeated
    /// by itself.<br/>
    /// It happens when an argument or a result cannot go to that kind of instance (a SharedArrayBuffer to a shared worker), and in Firefox, rarely, without a reason.
    /// </summary>
    public class MessageLostException : Exception
    {
        /// <summary>
        /// Creates a new instance
        /// </summary>
        public MessageLostException() : base("The browser could not read the message with this call, or the one with its answer (messageerror). The call may have run or not.") { }
    }
}
