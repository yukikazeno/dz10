namespace HomeTask121
{
    public class Complex
    {
        private double _real;
        private double _imaginary;

        public double Real => _real;
        public double Imaginary => _imaginary;

        public Complex(double real, double imaginary)
        {
            _real = real;
            _imaginary = imaginary;
        }

        public static Complex operator +(Complex z1, Complex z2)
        {
            return new Complex(z1._real + z2._real, z1._imaginary + z2._imaginary);
        }

        public static Complex operator -(Complex z1, Complex z2)
        {
            return new Complex(z1._real - z2._real, z1._imaginary - z2._imaginary);
        }

        public static Complex operator *(Complex z1, Complex z2)
        {
            double realPart = z1._real * z2._real - z1._imaginary * z2._imaginary;
            double imagPart = z1._real * z2._imaginary + z1._imaginary * z2._real;
            return new Complex(realPart, imagPart);
        }

        public static bool operator ==(Complex z1, Complex z2)
        {
            if (ReferenceEquals(z1, z2)) return true;
            if (z1 is null || z2 is null) return false;

            return z1._real == z2._real && z1._imaginary == z2._imaginary;
        }

        public static bool operator !=(Complex z1, Complex z2)
        {
            return !(z1 == z2);
        }

        public override bool Equals(object obj)
        {
            return obj is Complex other && this == other;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_real, _imaginary);
        }

        public override string ToString()
        {
            if (_imaginary == 0)
                return $"{_real}";
            if (_real == 0)
                return $"{_imaginary}i";
            if (_imaginary < 0)
                return $"{_real} - {Math.Abs(_imaginary)}i";

            return $"{_real} + {_imaginary}i";
        }
        }
    }