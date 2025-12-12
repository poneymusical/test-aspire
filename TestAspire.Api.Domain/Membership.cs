namespace TestAspire.Api.Domain;

public class Membership
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    
    public Person Person { get; private set; }
    
    public Department Department { get; private set; }
    
    public DateTimeOffset JoinedDate { get; private set; } = DateTimeOffset.UtcNow;
    
    public DateTimeOffset? LeftDate { get; private set; }
    
    public bool IsActive => !LeftDate.HasValue;
    
    internal Membership(Person person, Department department)
    {
        Person = person;
        Department = department;
    }
    
#pragma warning disable CS8618
    // ReSharper disable once UnusedMember.Local
    private Membership() { }
#pragma warning restore CS8618

    internal void Leave()
    {
        if (LeftDate.HasValue)
            throw new InvalidOperationException("Person has already left");
        LeftDate = DateTimeOffset.UtcNow;
    }
}