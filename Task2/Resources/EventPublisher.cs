namespace HobbyTracker
{
    public delegate void EventOccurredHandler(string eventName);

    public class EventPublisher
    {
        public event EventOccurredHandler OnEventOccurred;

        public void TriggerEvent(string eventName)
        {
            if (OnEventOccurred != null)
            {
                OnEventOccurred(eventName);
            }
        }
    }
}
