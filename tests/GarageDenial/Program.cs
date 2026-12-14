using System;
using vMenuClient;

static void Check(string reply, string expected)
{
    string message = GarageDenial.Explain(reply);
    if (!message.Contains(expected) || message.Contains("raw-data"))
        throw new Exception("Unexpected garage message: " + message);
}

Check(null, "не отвечает");
Check("deny", "Проверьте роль");
Check("deny|department|pd|hp", "гараже SAHP");
Check("deny|requirements|hp|US Отделы — Air Operations Division (AOD)", "Air Operations Division (AOD)");
Check("deny|requirements|hp|<raw-data>", "карточку");
Check("deny|unlinked|pd|", "привязан");
Check("deny|ambiguous|pd|", "несколько активных");
Check("deny|membership|pd|", "LSPD / LSSD / BCSO");
Check("deny|rent|pd|", "аренды");
Check("deny|buy|pd|", "покупку");
Check("deny|paid|pd|", "покупки или действующей аренды");
Check("deny|timeout|pd|", "вовремя");
Check("deny|service|pd|raw-data", "Попробуйте позже");
Console.WriteLine("Garage denial messages passed");
