using System.Runtime.InteropServices;
using ArmaExtension.NET.RV;
using ArmaExtension.NET.Service;

namespace Example.Service;

public class RVCallbackRegistry : IRVCallbackRegistry
{
    private RVExtensionCallback? _CallbackRegister;
    private RVExtensionCallback CallbackRegister
    {
        set => _CallbackRegister = value;
        get => _CallbackRegister ?? throw new InvalidOperationException($"{nameof(RVExtensionCallback)} has not been set.");
    }

    public RVResult SetCallBackPtr(in RVMethod method)
    {
        CallbackRegister = Marshal.GetDelegateForFunctionPointer<RVExtensionCallback>(method.CallbackPtr);
        return method.Ok();
    }
    public int Callback(string name, string function, string data)
        => CallbackRegister(name, function, data);
}
