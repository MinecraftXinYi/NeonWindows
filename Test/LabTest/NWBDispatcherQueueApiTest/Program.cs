// See https://aka.ms/new-console-template for more information
using NeonWindows.ABI.System;
using System.Runtime.InteropServices;
using Windows.System;

Console.WriteLine("Hello, World!");
Console.ReadKey();
Thread thread = new(() =>
{
    Console.WriteLine("Testing native api GetDispatcherQueueForCurrentThread...");
    Console.WriteLine($"HRESULT: {DispatcherQueueApi2.GetDispatcherQueueForCurrentThread(out nint pDispatcherQueue)}");
    Console.WriteLine($"Return value: {pDispatcherQueue}");
    Console.ReadKey();
    Console.WriteLine("Testing native api CreateDispatcherQueueForCurrentThread...");
    Console.WriteLine($"HRESULT: {DispatcherQueueApi2.CreateDispatcherQueueForCurrentThread(out pDispatcherQueue)}");
    Console.WriteLine($"Return value: {pDispatcherQueue}");
    Console.ReadKey();
    Console.WriteLine("Testing native api GetDispatcherQueueForCurrentThread...x2");
    Console.WriteLine($"HRESULT: {DispatcherQueueApi2.GetDispatcherQueueForCurrentThread(out pDispatcherQueue)}");
    Console.WriteLine($"Return value: {pDispatcherQueue}");
    Console.ReadKey();
    Console.WriteLine("Testing native api CreateDispatcherQueueForCurrentThread...x2");
    Console.WriteLine($"HRESULT: {DispatcherQueueApi2.CreateDispatcherQueueForCurrentThread(out pDispatcherQueue)}");
    Console.WriteLine($"Return value: {pDispatcherQueue}");
    Console.ReadKey();
    DispatcherQueue dispatcherQueue = DispatcherQueue.FromAbi(pDispatcherQueue);
    Console.WriteLine($"DispatcherQueue Object: {dispatcherQueue}");
    Console.ReadKey();
});
thread.SetApartmentState(ApartmentState.STA);
thread.Start();
thread.Join();
