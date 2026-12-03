using MicroFour.StrataFrame.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Native;
using JAGManager.BusinessObjects;
using DevExpress.XtraEditors;

namespace JAGManager.Classes
{
    class DevExpressMethods
    {

        public static System.Collections.ArrayList GetGridLayoutList(int userPK, GlobalEnums.FormGridID formGridID)
        {
            System.Collections.ArrayList loList = new System.Collections.ArrayList();

            using (UsersGridLayoutsBO loBO = new UsersGridLayoutsBO())
            {

                // Add the Default value
                loList.Add(GlobalVariablesConstants.GRID_LAYOUT_DEFAULT_DESCRIPTION);

                // Add table record values
                loBO.FillByUserPKAndFormGridID(userPK, formGridID);
                loBO.Sort = "ugl_Description";
                foreach (UsersGridLayoutsBO loBOItem in loBO.GetEnumerable())
                {
                    loList.Add(loBOItem.ugl_Description);
                }
            }
            return loList;
        }
        
        public static void RestoreGridLayoutFromDB(DevExpress.XtraGrid.Views.Base.BaseView view, int userPK, string description, GlobalEnums.FormGridID formGridID)
        {
            using (UsersGridLayoutsBO loBO = new UsersGridLayoutsBO())
            {
                // Determine if system should use the system grid default layout
                if (description.Equals(GlobalVariablesConstants.GRID_LAYOUT_DEFAULT_DESCRIPTION))
                {
                    loBO.FillByDescriptionAndFormGridID(description, formGridID);
                }
                else
                {
                    // Fill the BO with the layout saved by the user
                    loBO.FillByUserPKAndDescriptionAndFormGridID(userPK, description, formGridID);
                }

                // Determine if the fill methods found a record
                if (loBO.Count > 0)
                {
                    //System.Byte[] loByteArray = loBO.ugl_Data;
                    if (loBO.ugl_Data != null)
                    {
                        using (System.IO.MemoryStream loStream = new System.IO.MemoryStream(loBO.ugl_Data))
                        {
                            // Fill the memory stream with the layout data
                            loStream.Seek(0, System.IO.SeekOrigin.Begin);
                            // Restore the grid layout from the steam
                            view.RestoreLayoutFromStream(loStream);
                        }
                    }
                }
            }
        }

        public static bool SaveGridLayoutToDB(DevExpress.XtraGrid.Views.Base.BaseView view, int userPK, string description, GlobalEnums.FormGridID formGridID)
        {
            // Determine if this is the default layout
            if (description.ToUpper() == GlobalVariablesConstants.GRID_LAYOUT_DEFAULT_DESCRIPTION.ToUpper())
            {

                // Determine if user is an administrator
                if (MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.IsAdministrator)
                {
                    // Clear user value when saving a default layout
                    userPK = 0;
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Unable to save Default Layout.  You must contact your system administrator to change the Default layout.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }

                //// Determine if the debug mode is on
                //if (!VariablesConstants.IsDebugMode)
 
            }

            using (System.IO.MemoryStream stream = new System.IO.MemoryStream())
            {
                view.SaveLayoutToStream(stream);

                byte[] blob = stream.ToArray();
                using (UsersGridLayoutsBO loBO = new UsersGridLayoutsBO())
                {

                    // Determine if this the default layout
                    if (description.Equals(GlobalVariablesConstants.GRID_LAYOUT_DEFAULT_DESCRIPTION))
                    {
                        loBO.FillByDescriptionAndFormGridID(description, formGridID);
                    }
                    else
                    {
                        loBO.FillByUserPKAndDescriptionAndFormGridID(userPK, description, formGridID);
                    }

                    // Determine if table has an existing layout record with the same name
                    if (loBO.Count > 0)
                    {
                        string loMsg = String.Format("Do you want to replace [{0}] with the current layout?", description);
                        if (XtraMessageBox.Show(loMsg, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            loBO.Edit();
                            loBO.ugl_Data = blob;
                            loBO.Save();
                        }
                    }
                    else
                    {
                        loBO.NewRow();
                        loBO.ugl_Description = description;
                        loBO.ugl_Data = blob;
                        loBO.ugl_us_PK = userPK;
                        loBO.ugl_FormGridID = (int)formGridID; //Enums.FormGridID.Reports_uctlTimeEventsUnionGrid_TimeEvents_Export;
                        loBO.Save();
                        return true;
                    }
                }
            }
            return false;
        }


        public static string RichEditControlConvertByteArrayToRTF(byte[] convertByteArray)
        {
            RichEditControl loRichEditControl = new RichEditControl();
            using (System.IO.MemoryStream loMem = new System.IO.MemoryStream())
            {
                // Write the signature bytes to a memory stream
                loMem.Write(convertByteArray, 0, convertByteArray.Length); //mem.Write(cct_Signature, 0, cct_Signature.Length)
                loMem.Seek(0, System.IO.SeekOrigin.Begin);
                loMem.ToArray();
                loRichEditControl.LoadDocument(loMem, DevExpress.XtraRichEdit.DocumentFormat.Rtf);
                string loRtf = loRichEditControl.RtfText;
                return loRtf;
            }
        }

        public static RichEditControl RichEditControlConvertByteArrayToControl(byte[] convertByteArray)
        {
            RichEditControl loRichEditControl = new RichEditControl();
            using (System.IO.MemoryStream loMem = new System.IO.MemoryStream())
            {
                // Write the signature bytes to a memory stream
                loMem.Write(convertByteArray, 0, convertByteArray.Length); //mem.Write(cct_Signature, 0, cct_Signature.Length)
                loMem.Seek(0, System.IO.SeekOrigin.Begin);
                loMem.ToArray();
                loRichEditControl.LoadDocument(loMem, DevExpress.XtraRichEdit.DocumentFormat.Rtf);
                return loRichEditControl;
            }
        }


        //private void InsertRichEditControlFooter(RichEditControl richEditControl)
        //{
        //    DocumentPosition pos = richEditControl.Document.CaretPosition;
        //    SubDocument doc = pos.BeginUpdateDocument();
        //    Paragraph par = doc.GetParagraph(pos);
        //    DocumentPosition newPos = doc.CreatePosition(par.Range.End.ToInt() - 1);

        //    StringBuilder loSB = new StringBuilder();

        //    loSB.AppendLine("");
        //    loSB.AppendLine("Footer Line 1");
        //    loSB.AppendLine("Footer Line 2");
        //    loSB.AppendLine("");
        //    loSB.AppendLine("Footer Line 4");
        //    doc.InsertText(newPos, loSB.ToString());

        //    //doc.InsertText(newPos, "<<Appended to Paragraph End>>");
        //    pos.EndUpdateDocument(doc);
        //}

        public static void RichEditControlCopyFromAndInsertTo(RichEditControl richEditControlCopyFrom, RichEditControl richEditControlInsertTo)
        {
            DocumentPosition pos = richEditControlInsertTo.Document.CaretPosition;
            SubDocument doc = pos.BeginUpdateDocument();
            Paragraph par = doc.GetParagraph(pos);
            DocumentPosition newPos = doc.CreatePosition(par.Range.End.ToInt() - 1);

            byte[] loDoc;

            loDoc = RichEditControlGetByteArray(richEditControlCopyFrom);

            using (System.IO.MemoryStream loMem = new System.IO.MemoryStream())
            {
                // Write the signature bytes to a memory stream
                loMem.Write(loDoc, 0, loDoc.Length); //mem.Write(cct_Signature, 0, cct_Signature.Length)
                loMem.Seek(0, System.IO.SeekOrigin.Begin);
                richEditControlInsertTo.Document.InsertDocumentContent(newPos, loMem, DevExpress.XtraRichEdit.DocumentFormat.Rtf);
                //this.richEditControl2.LoadDocument(loMem, DevExpress.XtraRichEdit.DocumentFormat.Rtf);
            }
            pos.EndUpdateDocument(doc);
        }

        public static byte[] RichEditControlGetByteArray(RichEditControl richEditCtrl)
        {
            System.IO.MemoryStream loStream = new System.IO.MemoryStream();
            richEditCtrl.SaveDocument(loStream, DevExpress.XtraRichEdit.DocumentFormat.Rtf);
            return loStream.ToArray();
        }

        public static System.IO.MemoryStream RichEditControlGetMemoryStream(RichEditControl richEditCtrl, bool isHtmlFormat)
        {
            System.IO.MemoryStream loStream = new System.IO.MemoryStream();
            if (isHtmlFormat)
            {
                richEditCtrl.SaveDocument(loStream, DevExpress.XtraRichEdit.DocumentFormat.Html);
            }
            else
            {
                richEditCtrl.SaveDocument(loStream, DevExpress.XtraRichEdit.DocumentFormat.Rtf);
            }
            return loStream;
        }

        public static void RichEditControlCopyObjectToClipBoard(object objectData)
        {
            byte[] loByteArray = (byte[])objectData;
            RichEditControl loRichEditControl = new RichEditControl();
            loRichEditControl = DevExpressMethods.RichEditControlConvertByteArrayToControl(loByteArray);
            Clipboard.SetData(System.Windows.Forms.DataFormats.Rtf, loRichEditControl.Document.RtfText);
        }

        public static void RichEditControlInsertByteArray(RichEditControl richEditControlInsertInto, byte[] byteArray)
        {
            DocumentPosition pos = richEditControlInsertInto.Document.CaretPosition;
            SubDocument doc = pos.BeginUpdateDocument();
            Paragraph par = doc.GetParagraph(pos);
            DocumentPosition newPos = doc.CreatePosition(par.Range.End.ToInt() - 1);

            using (System.IO.MemoryStream loMem = new System.IO.MemoryStream())
            {
                // Write the signature bytes to a memory stream
                loMem.Write(byteArray, 0, byteArray.Length);
                loMem.Seek(0, System.IO.SeekOrigin.Begin);
                richEditControlInsertInto.Document.InsertDocumentContent(newPos, loMem, DevExpress.XtraRichEdit.DocumentFormat.Rtf);
            }
            pos.EndUpdateDocument(doc);
        }

        public static void RichEditControlInsertText(RichEditControl richEditControl, string textString)
        {
            DocumentPosition pos = richEditControl.Document.CaretPosition;
            SubDocument doc = pos.BeginUpdateDocument();
            Paragraph par = doc.GetParagraph(pos);
            DocumentPosition newPos = doc.CreatePosition(par.Range.End.ToInt() - 1);

            doc.InsertText(newPos, textString);

            //doc.InsertText(newPos, "<<Appended to Paragraph End>>");
            pos.EndUpdateDocument(doc);
        }

        public static void AppendNodes(TreeList treeListObject, Dictionary<int, string> treeItems, TreeListNode aNode, string root, string root2)
        {

            // Establish locals
            Cursor currentCursor = Cursor.Current;

            Cursor.Current = Cursors.WaitCursor;

            treeListObject.BeginUnboundLoad();
            TreeListNode node;

            // Iterate through group controls dictionary collection to append to as a tree node
            foreach (KeyValuePair<int, string> loPair in treeItems)
            {
                node = treeListObject.AppendNode(new object[] { loPair.Value }, aNode);
                node.Tag = loPair.Key;
                try
                {
                    if (root == "")
                        node.HasChildren = false; //KeyByName(s, "").SubKeyCount > 0;
                    else
                        node.HasChildren = true; // KeyByName(root, (root2 != "" ? root2 + "\\" + s : s)).SubKeyCount > 0;

                    //node.Tag = true;

                }
                catch { }
            }

            treeListObject.EndUnboundLoad();

            Cursor.Current = currentCursor;
        }


        public static void CopyCellValueToClipboard(DevExpress.XtraGrid.Views.Base.ColumnView view, int rowHandle, GridColumn column)
        {
            // Control-C Example
            //   if(e.KeyChar == 3) {
            //CopyCellValueToClipboard(gridView1.FocusedRowHandle, gridView1.FocusedColumn);
            //e.Handled = true;


            Clipboard.SetText(view.GetRowCellDisplayText(rowHandle, column));
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="checkBoxFieldName"></param>
        /// <param name="isByCheckBox"></param>
        /// <returns> A dictionary where the key is the key value and the string is the name of the field</returns>
        public static Dictionary<int, string> GetGridColumnIntegerStringPairValuesByIsCheckBoxBoolValue(DevExpress.XtraGrid.Views.Base.ColumnView view,
                        string intKeyFieldName, string checkBoxFieldName, bool isByCheckBox)
        {

            // Declare locals
            Dictionary<int, string> loDictionary = new Dictionary<int, string>();

            //System.Collections.ArrayList loColumnValues = new System.Collections.ArrayList();

            object loColValue;
            object loColCheckBoxFieldNameValue;
            System.Data.DataRow loDR;

            // Traverse through grid records
            for (int i = 0; i <= view.DataRowCount - 1; i++)
            {
                // Get record
                loDR = view.GetDataRow(i);

                // Get field value of record
                loColValue = loDR[intKeyFieldName];

                if (isByCheckBox)
                {
                    loColCheckBoxFieldNameValue = loDR[checkBoxFieldName];

                    // Determine if fields value is not equal to 0 and check marked
                    if (loColValue.ToString() != "0" && (bool)loColCheckBoxFieldNameValue == true)
                    {
                        loDictionary.Add(Convert.ToInt32(loColValue), intKeyFieldName);
                    }
                }
                else
                {
                    // Determine if fields value is not equal to 0
                    if (loColValue.ToString() != "0")
                    {
                        loDictionary.Add(Convert.ToInt32(loColValue), intKeyFieldName);
                    }

                }

            }
            return loDictionary;
        }


        public static string GetSelectedColumnDataType(DevExpress.XtraGrid.Views.Base.ColumnView view, string columnFieldName)
        {
            if (view.SelectedRowsCount > 0)
            {
                object loObj;
                loObj = GetGridFocusedRowColumnValue(view, columnFieldName);
                if (loObj != null)
                {
                    string loType = loObj.GetType().ToString();
                    //if (loType != "System.DBNull")
                    //    return true;
                    return loType;
                }
            }
            return string.Empty;
        }

        public static void SetGridColumnsReadOnly(DevExpress.XtraGrid.Views.Base.ColumnView view)
        {
            foreach (DevExpress.XtraGrid.Columns.GridColumn loCol in view.Columns)
            {
                loCol.OptionsColumn.ReadOnly = true;
            }
        }

        public static void SetGridColumnsReadOnlyPropertiesForMemoExEditRepository(DevExpress.XtraGrid.Views.Base.ColumnView view, List<string> memoExEditRepoFieldNameList)
        {
            foreach (DevExpress.XtraGrid.Columns.GridColumn loCol in view.Columns)
            {
                loCol.OptionsColumn.AllowEdit = false;
            }

            foreach (DevExpress.XtraGrid.Columns.GridColumn loMemoExEditCol in view.Columns)
            {
                foreach (string loFieldName in memoExEditRepoFieldNameList)
                {
                    if (loMemoExEditCol.FieldName.Equals(loFieldName))
                    {
                        loMemoExEditCol.OptionsColumn.ReadOnly = true;
                        loMemoExEditCol.OptionsColumn.AllowEdit = true;
                    }
                }
            }
        }


        public static bool IsSelectedDateColumnNull(DevExpress.XtraGrid.Views.Base.ColumnView view, string columnFieldName)
        {

            // This is the value returned by the Strataframe BO when the date is null in the record
            DateTime loNullDate = new DateTime(1800, 1, 1);
            if (view.SelectedRowsCount > 0)
            {
                object loObj;
                loObj = GetGridFocusedRowColumnValue(view, columnFieldName);
                if (loObj != null)
                {
                    string loType = loObj.GetType().ToString();
                    if (loType == "System.DBNull" || (DateTime)loObj == loNullDate)
                        return true;
                }
            }
            return false;
        }
        /// <summary>
        /// Example for programmatically exporting the grid
        /// </summary>
        //private void ExportGridView()
        //{
        //    // Create a PrintingSystem component.
        //    DevExpress.XtraPrinting.PrintingSystem ps = new DevExpress.XtraPrinting.PrintingSystem();

        //    // Create a link that will print a control.
        //    DevExpress.XtraPrinting.PrintableComponentLink link = new PrintableComponentLink(ps);

        //    // Specify the control to be printed.
        //    link.Component = gridControl;

        //    // Generate the report.
        //    link.CreateDocument();

        //    // Export the report to a PDF file.
        //    string filePath = @"c:\gridcontrol.csv";
        //    link.PrintingSystem.ExportToCsv(filePath);

        //    // Use the code below if you want the created file to be automatically
        //    // opened in the appropriate application.
        //    System.Diagnostics.Process process = new System.Diagnostics.Process();
        //    process.StartInfo.FileName = filePath;
        //    process.Start();

        //}

        public enum GridHitInfoEnum
        {
            [EnumDisplayValue("<NONE>")]
            None,
            [EnumDisplayValue("RowIndicator")]
            RowIndicator,
            [EnumDisplayValue("RowCell")]
            RowCell,
            [EnumDisplayValue("Row")]
            Row
        }

        /// <summary>
        /// Wrapper class for the GridHitInfo enums
        /// </summary>
        /// <remarks></remarks>
        public class GridHitInfo
        {
            private GridHitInfo()
            {
            }
            static GridHitInfo()
            {
                //-- Initialize address types with enums
                _list.Add(GridHitInfoEnum.Row);
                _list.Add(GridHitInfoEnum.RowCell);
                _list.Add(GridHitInfoEnum.RowIndicator);
            }

            private static System.Collections.Generic.List<GridHitInfoEnum> _list = new System.Collections.Generic.List<GridHitInfoEnum>();
            public static GridHitInfoEnum[] GetListOfGridHitInfoEnums()
            {
                GridHitInfoEnum[] gridHitInfoEnums = new GridHitInfoEnum[_list.Count];
                _list.CopyTo(gridHitInfoEnums, 0);
                return gridHitInfoEnums;
            }
        }

        public static DevExpressMethods.GridHitInfoEnum GetGridHitInfoEnum(DevExpress.XtraGrid.Views.Base.BaseView view, System.Drawing.Point point)
        {
            DevExpress.XtraGrid.Views.Grid.ViewInfo.GridHitInfo hi = new DevExpress.XtraGrid.Views.Grid.ViewInfo.GridHitInfo();
            hi = view.CalcHitInfo(point) as DevExpress.XtraGrid.Views.Grid.ViewInfo.GridHitInfo;
            foreach (GridHitInfoEnum hitinfoEnum in GridHitInfo.GetListOfGridHitInfoEnums())
            {
                if (hi.HitTest.ToString() == Common.GetEnumDisplayValue(hitinfoEnum))
                {
                    return hitinfoEnum;
                }
            }
            return GridHitInfoEnum.None;

            //ShowHitInfo(advBandedGridView1.CalcHitInfo(New Point(e.X, e.Y)))
            //Dim cgv As DevExpress.XtraGrid.Views.Base.ColumnView = CType(GridControl2.MainView, DevExpress.XtraGrid.Views.Base.ColumnView)
            //lbHitTest.Text = hi.HitTest.ToString()
            //If hi.Band Is Nothing Then
            //	lbBand.Text = "No band"
            //Else
            //	lbBand.Text = hi.Band.Caption
            //End If
            //If hi.Column Is Nothing Then
            //	lbColumn.Text = "No column"
            //Else
            //	lbColumn.Text = hi.Column.Caption
            //End If
            //lbRow.Text = hi.RowHandle.ToString()
            //If hi.Column Is Nothing OrElse hi.RowHandle = -1 Then
            //	lbCellValue.Text = " "
            //Else
            //	If hi.Column.FieldName = "Picture" Then
            //		lbCellValue.Text = ("Picture")
            //	Else
            //		lbCellValue.Text = (cgv.GetRowCellDisplayText(hi.RowHandle, hi.Column))
            //	End If
            //End If

        }

        public static System.Collections.ArrayList GetGridSelectedRowColumnValues(DevExpress.XtraGrid.Views.Base.ColumnView view, string columnFieldName)
        {
            System.Collections.ArrayList loList = new System.Collections.ArrayList();

            int[] loRows = view.GetSelectedRows();
            for (int i = 0; i < loRows.Length; i++)
            {
                //loCurrentRowHandle = view.GetSelectedRows().GetSelectedRows()(i);
                loList.Add(view.GetRowCellValue(loRows[i], columnFieldName));
            }
            return loList;
        }

        //public static System.Collections.ArrayList GetGridLayoutList(int userPK, Enums.FormGridID formGridID)
        //{
        //    System.Collections.ArrayList loList = new System.Collections.ArrayList();

        //    //using (UsersGridLayoutsBO loBO = new UsersGridLayoutsBO())
        //    //{

        //    //    // Add the Default value
        //    //    loList.Add(VariablesConstants.GRID_LAYOUT_DEFAULT_DESCRIPTION);

        //    //    // Add table record values
        //    //    loBO.FillByUserPKAndFormGridID(userPK, formGridID);
        //    //    loBO.Sort = "ugl_Description";
        //    //    foreach (UsersGridLayoutsBO loBOItem in loBO.GetEnumerable())
        //    //    {
        //    //        loList.Add(loBOItem.ugl_Description);
        //    //    }
        //    //}
        //    return loList;
        //}

        //Dictionary<string, int> dictionary =
        //new Dictionary<string, int>();

        public static Dictionary<int, DateTime> GetGridRowColumnValuesIntDateTimeDictionary(DevExpress.XtraGrid.Views.Base.ColumnView view, string columnIntFieldName, string columnDateTimeFieldName)
        {
            Dictionary<int, DateTime> colValues = new Dictionary<int, DateTime>();
            int loIntValue;
            DateTime loDateTimeValue;
            System.Data.DataRow loDR;
            if (view.DataRowCount > 0)
            {
                for (int i = 0; i < view.DataRowCount; i++)
                {
                    loDR = view.GetDataRow(i);
                    loIntValue = Convert.ToInt32(loDR[columnIntFieldName]);
                    loDateTimeValue = (DateTime)loDR[columnDateTimeFieldName];
                    colValues.Add(loIntValue, loDateTimeValue);
                }
                return colValues;
            }
            else
            {
                return null;
            }
        }

        public static System.Collections.ArrayList GetGridRowColumnValues(DevExpress.XtraGrid.Views.Base.ColumnView view, string columnFieldName)
        {
            System.Collections.ArrayList colValues = new System.Collections.ArrayList();
            System.Data.DataRow loDR;
            if (view.DataRowCount > 0)
            {
                for (int i = 0; i < view.DataRowCount; i++)
                {
                    loDR = view.GetDataRow(i);
                    colValues.Add(loDR[columnFieldName]);
                }
                return colValues;
            }
            else
            {
                return null;
            }
        }

        public static System.Collections.ArrayList GetGridRowColumnValuesByIntegerFieldValue(DevExpress.XtraGrid.Views.Base.ColumnView view, string columnValueFieldName, string integerColumnFieldName, int integerColumnFieldValue)
        {
            System.Collections.ArrayList colValues = new System.Collections.ArrayList();
            System.Data.DataRow loDR;
            object loColumnValueObj;
            if (view.DataRowCount > 0)
            {
                for (int i = 0; i < view.DataRowCount; i++)
                {
                    loDR = view.GetDataRow(i);
                    loColumnValueObj = loDR[integerColumnFieldName];
                    if (loColumnValueObj != null)
                    {
                        if (Convert.ToInt32(loColumnValueObj) == integerColumnFieldValue)
                            colValues.Add(loDR[columnValueFieldName]);
                    }
                }
                return colValues;
            }
            else
            {
                return null;
            }
        }

        public static System.Collections.ArrayList GetGridRowColumnValuesByBooleanFieldValue(DevExpress.XtraGrid.Views.Base.ColumnView view, string columnValueFieldName, string booleanColumnFieldName, bool booleanColumnFieldValue)
        {
            System.Collections.ArrayList colValues = new System.Collections.ArrayList();
            System.Data.DataRow loDR;
            object loColumnValueObj;
            if (view.DataRowCount > 0)
            {
                for (int i = 0; i < view.DataRowCount; i++)
                {
                    loDR = view.GetDataRow(i);
                    loColumnValueObj = loDR[booleanColumnFieldName];
                    if (loColumnValueObj != null)
                    {
                        if (Convert.ToBoolean(loColumnValueObj) == booleanColumnFieldValue)
                            colValues.Add(loDR[columnValueFieldName]);
                    }
                }
                return colValues;
            }
            else
            {
                return null;
            }
        }


        public static object GetGridFocusedRowColumnValue(DevExpress.XtraGrid.Views.Base.ColumnView view, string columnFieldName)
        {
            // Group row handles are negative.
            if (view.FocusedRowHandle < 0)
            {
                // No focus row in view 
                return null;
            }
            else
            {
                System.Data.DataRow loDR = view.GetDataRow(view.FocusedRowHandle);
                return loDR[columnFieldName];
            }
        }


        public static System.Collections.ArrayList GetGridViewColumnList(DevExpress.XtraGrid.Views.Base.ColumnView view)
        {
            System.Collections.ArrayList loColumns = new System.Collections.ArrayList();
            foreach (DevExpress.XtraGrid.Columns.GridColumn loCol in view.Columns)
            {
                loColumns.Add(String.Format("{0}|{1}", loCol.FieldName, loCol.Caption));
            }
            return loColumns;
        }


        public static object Get_UnBound_GridFocusedRowColumnValue(DevExpress.XtraGrid.Views.Base.ColumnView view, string columnFieldName)
        {
            // Group row handles are negative.
            if (view.FocusedRowHandle < 0)
            {
                // No focus row in view 
                return null;
            }
            else
            {
                //object loCellValue = view.GetRowCellValue(view.FocusedRowHandle, columnFieldName);
                //return loCellValue;
                return view.GetRowCellValue(view.FocusedRowHandle, columnFieldName);
            }

        }

        //public static void RestoreGridLayoutFromDB(DevExpress.XtraGrid.Views.Base.BaseView view, int userPK, string description, Enums.FormGridID formGridID)
        //{

            //using (UsersGridLayoutsBO loBO = new UsersGridLayoutsBO())
            //{
            //    // Determine if system should use the system grid default layout
            //    if (description.Equals(VariablesConstants.GRID_LAYOUT_DEFAULT_DESCRIPTION))
            //    {
            //        loBO.FillByDescriptionAndFormGridID(description, formGridID);
            //    }
            //    else
            //    {
            //        // Fill the BO with the layout saved by the user
            //        loBO.FillByUserPKAndDescriptionAndFormGridID(userPK, description, formGridID);
            //    }

            //    // Determine if the fill methods found a record
            //    if (loBO.Count > 0)
            //    {
            //        using (System.IO.MemoryStream loStream = new System.IO.MemoryStream(loBO.ugl_Data))
            //        {
            //            // Fill the memory stream with the layout data
            //            loStream.Seek(0, System.IO.SeekOrigin.Begin);
            //            // Restore the grid layout from the steam
            //            view.RestoreLayoutFromStream(loStream);
            //        }
            //    }
            //}
       // }


    }
}
