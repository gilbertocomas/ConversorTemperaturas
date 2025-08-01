namespace ConversorTemperaturas
{
    internal class TemperaturaFahrenheit
    {
        public double Valor { get; set; }

        public TemperaturaFahrenheit(double valor)
        {
            Valor = valor;
        }

        public static implicit operator TemperaturaCelsius(TemperaturaFahrenheit fahrenheit)
        {
            double celsius = (fahrenheit.Valor - 32) * 5 / 9;
            return new TemperaturaCelsius(celsius);
        }
    }
}
