>En array har en fast storlek. Vad händer om Disa plötsligt vill analysera flera månader, eller lägga till dagar i efterhand? Vilka begränsningar stöter ni på med en datastruktur av fast storlek?

Vårat svar:
Vår array med dagar skapas som en `List<int>`, då temperaturvärden bestämms med en `for`-loop som lägger till värden till listan beroende på `Days` värde inom `Temperature.cs`. Detta gör så att antal dagar man vill analysera är helt dynamisk, och man kan också ändra värden på `minValue` samt `maxValue` för att få andra temperaturprognoser. 

Däremot finns det ingen kod för att visa andra månader vilket gör så att det endast blir maj månad med teoretiskt sätt 2.1 miljarder dagar. Detta kan ändras visuelt genom att skriva ut när en månad ändras, som t.ex. varje 30 dagar. Men man kan också använda sig av en dictionary: `Dictionary<string, int>`. 