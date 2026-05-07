namespace SortingLab
{
    public class Sorter
    {
        public static void InsertionSort(Student[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                Student key = array[i];
                int j = i - 1;

                while (j >= 0 && array[j].Group > key.Group)
                {
                    array[j + 1] = array[j];
                    j = j - 1;
                }
                array[j + 1] = key;
            }
        }
    }
}