namespace ReadOnlyVector
{
    public class ReadOnlyVector
    {
        public readonly double X; // поля класса 
        public readonly double Y;

        public ReadOnlyVector(double x, double y) // метод, вызываемый при создании объекта
        {
            X = x;
            Y = y;
        }

        public ReadOnlyVector Add(ReadOnlyVector other) // сложение векторов (other - получившийся вектор)
        {
            return new ReadOnlyVector(this.X + other.X, this.Y + other.Y);
        }

        public ReadOnlyVector WithX(double newX) // создание копии с новым X
        {
            return new ReadOnlyVector(newX, this.Y); // метод не меняет текущий объект, а создаёт новый векторт (когда нужно "немного изменить" вектор, сохранив остальное)
        }

        public ReadOnlyVector WithY(double newY) // тоже самое по Y
        {
            return new ReadOnlyVector(this.X, newY);
        }
    }
}
