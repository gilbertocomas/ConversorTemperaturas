using ConversorTemperaturas;

//Conversión de Celsius a Fahrenheit
TemperaturaCelsius deCelsius = new TemperaturaCelsius(23.5);
TemperaturaFahrenheit aFahrenheit = deCelsius;

Console.WriteLine($"{deCelsius.Valor} Grados Celsius, son {aFahrenheit.Valor} Grados Fahrenheit");

//Conversión de Fahrenheit a Celsius
TemperaturaFahrenheit deFahrenheit = new TemperaturaFahrenheit(122);
TemperaturaCelsius aCelsius = deFahrenheit;

Console.WriteLine($"{deFahrenheit.Valor} Grados Fahrenheit, son {aCelsius.Valor} Grados Celsius");

Console.ReadKey();  
