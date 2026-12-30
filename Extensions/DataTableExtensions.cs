#region using directives
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
#endregion

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public static class DataTableExtensions
    {

        #region convert class/record collection to DataTable and populate rows
        // columns are created from the type's public properties
        public static DataTable ToDataTable<T>(this IEnumerable<T> items)
        {
            // get public properties once, used for columns and rows
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // table named after the type
            var table = new DataTable(typeof(T).Name);

            // add a column per property
            foreach (var prop in props)
            {
                // unwrap nullable to underlying type for column
                var columnType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                table.Columns.Add(prop.Name, columnType);
            }

            // add a row per item
            foreach (var item in items)
            {
                var row = table.NewRow();

                foreach (var prop in props)
                {
                    // null must be written as DBNull
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }

                table.Rows.Add(row);
            }

            return table;
        }
        #endregion

    }
}
