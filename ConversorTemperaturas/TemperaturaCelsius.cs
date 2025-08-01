namespace ConversorTemperaturas
{
    internal class TemperaturaCelsius
    {
        public double Valor { get; set; }

        public TemperaturaCelsius(double valor)
        {
            Valor = valor;
        }

        public static implicit operator TemperaturaFahrenheit(TemperaturaCelsius celsius)
        {
            double fahrenheit = (celsius.Valor * 9 / 5) + 32;
            return new TemperaturaFahrenheit(fahrenheit);
        }
    }
}
