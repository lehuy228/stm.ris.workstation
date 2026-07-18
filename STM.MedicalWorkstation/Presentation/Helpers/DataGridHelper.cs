using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;

namespace STM.MedicalWorkstation.Presentation.Helpers
{
    public static class DataGridHelper
    {
        public static void BindData<T>(GridControl gridControl, IEnumerable<T> data)
        {
            if (gridControl == null) return;

            gridControl.DataSource = data;
            gridControl.RefreshDataSource();
        }

        public static void ClearData(GridControl gridControl)
        {
            if (gridControl == null) return;

            gridControl.DataSource = null;
            gridControl.RefreshDataSource();
        }

        public static T GetSelectedRow<T>(GridView gridView) where T : class
        {
            if (gridView == null || gridView.FocusedRowHandle < 0)
                return null;

            return gridView.GetRow(gridView.FocusedRowHandle) as T;
        }

        public static List<T> GetSelectedRows<T>(GridView gridView) where T : class
        {
            var result = new List<T>();

            if (gridView == null)
                return result;

            var selectedRowHandles = gridView.GetSelectedRows();
            foreach (var rowHandle in selectedRowHandles)
            {
                if (rowHandle >= 0)
                {
                    var row = gridView.GetRow(rowHandle) as T;
                    if (row != null)
                    {
                        result.Add(row);
                    }
                }
            }

            return result;
        }

        public static void SetColumnWidth(GridView gridView, string fieldName, int width)
        {
            if (gridView == null) return;

            var column = gridView.Columns[fieldName];
            if (column != null)
            {
                column.Width = width;
            }
        }

        public static void HideColumn(GridView gridView, string fieldName)
        {
            if (gridView == null) return;

            var column = gridView.Columns[fieldName];
            if (column != null)
            {
                column.Visible = false;
            }
        }

        public static void ShowColumn(GridView gridView, string fieldName)
        {
            if (gridView == null) return;

            var column = gridView.Columns[fieldName];
            if (column != null)
            {
                column.Visible = true;
            }
        }

        public static void SetColumnCaption(GridView gridView, string fieldName, string caption)
        {
            if (gridView == null) return;

            var column = gridView.Columns[fieldName];
            if (column != null)
            {
                column.Caption = caption;
            }
        }

        public static void AutoSizeColumns(GridView gridView)
        {
            if (gridView == null) return;

            gridView.BestFitColumns();
        }
    }
}

