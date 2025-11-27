// In case you need some guidance: https://refactoring.guru/design-patterns/observer

namespace DesignPattern.Observer
{
    public class ConcreteObserver : IObserver
    {
        public string UserName { get; }

        public ConcreteObserver(string userName)
        {
            UserName = userName;
        }
        
        public void AddSubscriber(ISubject subject)
        {
            subject.RegisterObserver(this);
        }

        public void RemoveSubscriber(ISubject subject)
        {
            subject.RemoveObserver(this);
        }
        
        public void Update(string availability)
        {
            Console.WriteLine(
                $"Hello {UserName}, the product availability has changed to: {availability}");
        }
    }
}