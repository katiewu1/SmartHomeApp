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