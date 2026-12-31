# Reflektioner

## Del 1

### Vad är skillnaden mellan device is Washer och (Washer)device?
Med "device is Washer" så kontrollerar vi typen om det är "Washer"-typen. Variabeln device har fortfarande typen object.
Med "(Washer)device" så gör vi en explicit cast (unsafe cast) där referensen till objektet får typen "Washer".

### Varför fungerar washer.StartWash() när device.StartWash() inte gör det?
device.StartWash har fortfarande typen object medans washer.StartWash() så har vi sparat referensen typen "Washer" i variabeln "washer" och kan därmed använda de metoder som finns i "Washer"-klassen.

### Vilka två metoder tror du att du måste ändra om du lägger till en kaffebryggare?
RunMorningRoutine och ReportAllEnergy.

## Del 2

### Alla fem klasser har nu TurnOn(). Varför räcker inte det? Vilken typ har device i loopen?
"device" har typen "object" i loopen. Den känner inte till TurnOn/TurnOff metoderna.

## Del 3

### Vad händer om du försöker ändra IsOn direkt i Main? Testa med ett tillfälligt objekt av typen Appliance
Får Kompileringsfel "The property or indexer 'Appliance.IsOn' cannot be used in this context because the set accessor is inaccessible".
Det är för att property "IsOn" är nedlåst med "protected set". Det är bara "Appliance" och subklasser som kan ändra värdet. 

## Del 4

### Ta bort base.TurnOn() och kör igen. Vad säger utskriften? Vad är värdet på IsOn? Förklara skillnaden och återställ anropet.
Värdet "IsOn" ger false när vi tog bort "base.TurnOn()" för metoden från basklassen "Appliance" körs inte. 
Vi skriver endast ut meddelandet som finns i vår override-metod i Washer-klassen men vi sätter aldrig på apparaten.
En override ersätter basklassens metod så om vi vill använda basklassens funktioner så måste man anropa de med "base".

### Vilken metod kunde du ta bort ur en subklass och fortfarande anropa? Varifrån kommer den kod som körs då?
Jag kunde ta bort "TurnOff()" ur en subklass och fortfarande anropa den metoden. 
Koden som körs kommer från basklassen "Appliance". 

## Del 5

### Varför går device.TurnOn() att kompilera nu när det inte fungerade i del 2?
Det går att kompilera för att "device" har typen "Appliance" nu och kan nå metoden "TurnOn()".
Tidigare så hade "device" typen "object" som inte har någon aning om "TurnOn()"-metoden.

### Du använder samma anrop i varje varv. Vad avgör vilken metod som körs?
Vid metod som har skrivits över så används den typen som är aktuellt i just den loopvarvet. 
Vid en klass som ärver metoder från sin basklass så används den metoden som finns i basklassen.

### Vilken kod kunde du ta bort ur morgonrutinen och rapporten?
Jag kunde ta bort alla if/else-satser. Bytte även ut "object" mot "Appliance". 

### Vad visar rapporten? Varifrån kommer värdet? Hur skulle du upptäcka ett sådant fel om du hade hundra apparater?
Rapporten visar 0 kWh. Värdet kommer från basklassens metodanrop som returnerar värdet 0.
Det blir svårt att upptäcka sådana fel så därför är det bra med tester. 

### Hade programmet fortfarande fungerat om vi behållit konstruktorn som public? Vad skulle hända om vi i stället gjorde den private?
Programmet fungerar fortfarande även som public, men vid private så får vi kompileringsfel 
"Appliance.Appliance(string, string)' is inaccessible due to its protection level".

### Varför passar virtual för GetInfo() och abstract för GetDailyEnergyUsage()?
virtual passar GetInfo() för att alla apparater har samma grundinformation som märke och rum. 
Det går att använda metoden direkt från basklassen eller så skriver man över med override.
Medans i GetDailyEnergyUsage() så har alla apparater olika värde på energiförbrukningen, vilket gör att subklasserna måste implementera metoden själva.
virtual = tillåter en subklass att ändra beteendet
abstract = subklassen måste tillhandahålla beteendet
