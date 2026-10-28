using UnityEngine;

//TEST
public interface IDamageInterceptor
{
    void Process(DamageRequest req);
}

//TEST
public class DamageRequest
{
    public object Source;
    public bool Cancelled;
    public void Cancel() => Cancelled = true;
}