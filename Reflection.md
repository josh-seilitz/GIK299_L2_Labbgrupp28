>En array har en fast storlek. Vad händer om Disa plötsligt vill analysera flera månader, eller lägga till dagar i efterhand? Vilka begränsningar stöter ni på med en datastruktur av fast storlek?

Vårat svar:
Vår array med dagar skapas som en `List<int>`, då temperaturvärden bestämms med en `for`-loop som lägger till ...