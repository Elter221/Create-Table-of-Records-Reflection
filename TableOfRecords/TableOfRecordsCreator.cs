using System.Reflection;
using System.Text;

namespace TableOfRecords
{
    /// <summary>
    /// Presents method that write in table form to the text stream a set of elements of type T.
    /// </summary>
    public static class TableOfRecordsCreator
    {
        /// <summary>
        /// Write in table form to the text stream a set of elements of type T (<see cref="ICollection{T}"/>),
        /// where the state of each object of type T is described by public properties that have only build-in
        /// type (int, char, string etc.)
        /// </summary>
        /// <typeparam name="T">Type selector.</typeparam>
        /// <param name="collection">Collection of elements of type T.</param>
        /// <param name="writer">Text stream.</param>
        /// <exception cref="ArgumentNullException">Throw if <paramref name="collection"/> is null.</exception>
        /// <exception cref="ArgumentNullException">Throw if <paramref name="writer"/> is null.</exception>
        /// <exception cref="ArgumentException">Throw if <paramref name="collection"/> is empty.</exception>
        public static void WriteTable<T>(ICollection<T>? collection, TextWriter? writer)
        {
            _ = collection == null ?
                throw new ArgumentNullException(nameof(collection)) : collection;

            _ = collection.Count == 0 ?
                throw new ArgumentException($"{collection} is Empty", nameof(collection)) : collection;

            _ = writer == null ?
                throw new ArgumentNullException(nameof(writer)) : writer;

            PropertyInfo[] columnNames = collection.First()!.GetType().GetProperties();
            int paramCount = columnNames.Length;
            int[] columnWidth = GetLenOfRow(collection, paramCount);

            StringBuilder rowSeparator = new StringBuilder();
            StringBuilder rowData = new StringBuilder();

            for (int i = 0; i < paramCount; i++)
            {
                _ = rowSeparator.Append("+".PadRight(columnWidth[i] + 1, '-'));
                int dataLen = columnNames[i].Name.Length;
                _ = rowData.Append("|" + columnNames[i].Name
                    .PadLeft(dataLen + 1)
                    .PadRight(columnWidth[i]));
            }

            _ = rowSeparator.Append('+');
            _ = rowData.Append('|');

            writer.WriteLine(rowSeparator.ToString());
            writer.WriteLine(rowData.ToString());
            writer.WriteLine(rowSeparator.ToString());

            _ = rowData.Clear();

            foreach (T x in collection)
            {
                PropertyInfo[] data = x!.GetType().GetProperties();
                for (int i = 0; i < paramCount; i++)
                {
                    int dataLen = data[i].GetValue(x)!.ToString()!.Length;
                    rowData = data[i].PropertyType.IsValueType && data[i].PropertyType != typeof(char) ?
                        rowData.Append("|" + data[i].GetValue(x)!.ToString()!
                            .PadRight(dataLen + 1)
                            .PadLeft(columnWidth[i]))
                        : rowData.Append("|" + data[i].GetValue(x)!.ToString()!
                            .PadLeft(dataLen + 1)
                            .PadRight(columnWidth[i]));
                }

                _ = rowData.Append('|');
                writer.WriteLine(rowData.ToString());
                writer.WriteLine(rowSeparator.ToString());

                _ = rowData.Clear();
            }
        }

        /// <summary>
        /// Method to count the max length of a row.
        /// </summary>
        /// <typeparam name="T">Type selector. </typeparam>
        /// <param name="collection">Collection of elements of type T. </param>
        /// <param name="numOfParams">Total number of parameters. </param>
        /// <returns>Length of a row(including punktuation symbols). </returns>
        private static int[] GetLenOfRow<T>(ICollection<T>? collection, int numOfParams)
        {
            Type first = collection!.First()!.GetType();
            PropertyInfo[] propertiesArr = first.GetProperties();
            int[] arr = new int[numOfParams];
            for (int i = 0; i < numOfParams; i++)
            {
                arr[i] = propertiesArr[i].Name.Length + 2;
            }

            foreach (T x in collection!)
            {
                propertiesArr = x!.GetType().GetProperties();
                for (int i = 0; i < numOfParams; i++)
                {
                    arr[i] = Math.Max(arr[i], propertiesArr[i].GetValue(x)!.ToString()!.Length + 2);
                }
            }

            return arr;
        }
    }
}
