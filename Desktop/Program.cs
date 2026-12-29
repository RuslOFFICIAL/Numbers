using System.Text;
using Numbers_Core;
using Numbers_Desktop;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

const string menuASCII = " _______                      ___.                               \r\n \\      \\    __ __    _____   \\_ |__     ____   _______    ______\r\n /   |   \\  |  |  \\  /     \\   | __ \\  _/ __ \\  \\_  __ \\  /  ___/\r\n/    |    \\ |  |  / |  Y Y  \\  | \\_\\ \\ \\  ___/   |  | \\/  \\___ \\ \r\n\\____|__  / |____/  |__|_|  /  |___  /  \\___  >  |__|    /____  >\r\n        \\/                \\/       \\/       \\/                \\/ ";
Console.WriteLine(menuASCII);

TerminalSession session = new(new ConsolePlatform());
Console.CancelKeyPress += (_, e) => e.Cancel = session.CancelSave();
session.Start();
while (!session.IsExited)
{
	await session.HandleInputAsync(Console.ReadLine());
}

// All ASCII arts are from https://patorjk.com/software/taag/#p=display&f=Graffiti&t=N+u+m+b+e+r+s&x=none&v=4&h=4&w=80&we=false
