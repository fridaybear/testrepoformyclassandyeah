using System.Net.WebSockets;

//ClientWebSocket clock = new ClientWebSocket();

Clock clock = new Clock();

while (clock.isRunning)
{
    clock.Tick();
    clock.Display();
    Thread.Sleep(1000);
}