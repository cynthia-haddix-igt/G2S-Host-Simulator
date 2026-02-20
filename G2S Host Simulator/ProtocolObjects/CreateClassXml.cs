using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace G2S_Host_Simulator.ProtocolObjects
{
    using System.Collections.Generic;

    /// <summary>
    /// Class to create XML documents for G2S Class information
    /// </summary>
    public partial class CreateClassXml : Form
    {
        #region Private Fields

        /// <summary>
        /// Instance of Protocol Implemented.
        /// </summary>
        private readonly ProtocolImplemented classesImplemented;

        /// <summary>
        /// Default schema mode.
        /// </summary>
        private const string DefaultSchemaMode = "Default";

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Constructor.
        /// </summary>
        public CreateClassXml()
        {
            InitializeComponent();

            classesImplemented = ProtocolImplemented.Instance;

            // Initialize the existing class combo box and default values
            UpdateExistingClassList();
            cmbClassMode.Text = DefaultSchemaMode;
        }

        #endregion Public Methods

        #region Private Methods
        
        /// <summary>
        /// Populate the form with existing class data
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CmbEditClassSelectedIndexChanged(object sender, EventArgs e)
        {
            var cmbBox = (ComboBox)sender;
            // Get selected class - [SchemaMode - ClassName]
            var selectedClass = cmbBox.SelectedItem.ToString().Split('-')
                               .Select(s => s.Trim())
                               .Where(s => s != String.Empty)
                               .ToArray();
            if(selectedClass.Count() == 2)
            {
                // PopulateForm(ClassName, SchemaMode)
                PopulateForm(selectedClass[1], selectedClass[0]);
            }
            ActiveControl = lblLoad;
        }

        /// <summary>
        /// Update the namespace value for requests and responses to match the class namespace 
        /// by default.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TxbClassNamespaceTextChanged(object sender, EventArgs e)
        {
            var dataGridViewCellStyleNamespace = new DataGridViewCellStyle
            {
                NullValue = ((TextBox)sender).Text,
                ForeColor = System.Drawing.Color.Black
            };
            RequestNamespace.DefaultCellStyle = dataGridViewCellStyleNamespace;
            ResponseNamespace.DefaultCellStyle = dataGridViewCellStyleNamespace;
        }

        /// <summary>
        /// Allow single click edit mode in the datagrids.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DataGridViewMouseUp(object sender, MouseEventArgs e)
        {
            var dg = (DataGridView)sender;
            if(e.Button == MouseButtons.Left)
            {
                var hitTestInfo = dg.HitTest(e.X, e.Y);
                if(hitTestInfo.Type == DataGridViewHitTestType.Cell)
                {
                    dg.BeginEdit(true);
                }
                else
                {
                    dg.EndEdit();
                }
            }
        }

        private void DataGridViewEditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if(e.Control is DataGridViewTextBoxEditingControl)
            {
                var tb = e.Control as DataGridViewTextBoxEditingControl;
                tb.KeyDown -= DataGridViewKeyDown;
                tb.KeyDown += DataGridViewKeyDown;
            }
        }

        private void DataGridViewKeyDown(object sender, KeyEventArgs e)
        {
            // Handle multi-line pastes by the user
            if(e.Control && e.KeyCode == Keys.V)
            {
                var dg = ((DataGridViewTextBoxEditingControl)sender).EditingControlDataGridView;
                string pasteText = Clipboard.GetText();
                string[] pasteLine = pasteText.Split('\n');
                // Get the current row and column
                int row = dg.CurrentCell.RowIndex;
                int col = dg.CurrentCell.ColumnIndex;
                // Process each line on the clipboard
                foreach(var line in pasteLine)
                {
                    // Only parse if the line has data
                    if(line.Trim().Length > 0)
                    {
                        // Split clipboard line on tab
                        var pasteCells = line.Split('\t').Cast<object>().ToList();
                        // Process cells from the current column to the end of the datagridview
                        for(int i = 0; i < dg.Columns.Count; i++)
                        {
                            // Fill the columns before the pasted data with existing data or empty data
                            if(i < col)
                            {
                                pasteCells.Insert(i, (row < dg.Rows.Count) ? GetCellValue(dg.Rows[row], i) : "");
                            }
                            // Check if a pasted value is available for the column
                            else if(i < pasteCells.Count())
                            {
                                // If it's a checkbox column, set the object to boolean
                                if(dg.Rows[row].Cells[i].GetType() == typeof(DataGridViewCheckBoxCell))
                                {
                                    bool checkValue;
                                    Boolean.TryParse(pasteCells[i].ToString(), out checkValue);
                                    pasteCells[i] = checkValue;
                                }
                                else
                                {
                                    pasteCells[i] = pasteCells[i].ToString().Trim();
                                }
                            }
                            // Fill the columns after the pasted data with existing data or empty data
                            else
                            {
                                pasteCells.Add((row < dg.Rows.Count) ? GetCellValue(dg.Rows[row], i) : "");
                            }
                        }

                        // If more data was pasted than existing rows, add a row
                        if(row >= dg.Rows.Count || dg.Rows[row].IsNewRow)
                        {
                            dg.Rows.Add(pasteCells.ToArray());
                        }
                        // Replace an existing row
                        else
                        {
                            dg.Rows.RemoveAt(row);
                            dg.Rows.Insert(row, pasteCells.ToArray());
                        }
                    }
                    row++;
                }
            }
        }

        /// <summary>
        /// Reset the form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnClearClick(object sender, EventArgs e)
        {
            cmbEditClass.Text = "";
            txbClassName.Text = string.Empty;
            txbClassNamespace.Text = string.Empty;
            txbClassSchemaFile.Text = string.Empty;
            cmbClassMode.Text = DefaultSchemaMode;
            chbHostOwned.Checked = false;
            txbHeartbeat.Text = string.Empty;
            dgvNamespaces.Rows.Clear();
            dgvRequests.Rows.Clear();
            dgvResponses.Rows.Clear();
            dgvErrors.Rows.Clear();
            dgvEvents.Rows.Clear();
        }

        /// <summary>
        /// Cancel and close the form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCancelClick(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Submit the form and save the class file.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnSubmitClick(object sender, EventArgs e)
        {
            var result = DialogResult.Yes;
            string message;

            // Prompt the user to overwrite class if it already exists
            if(classesImplemented.ClassFileExists(txbClassName.Text, txbClassNamespace.Text))
            {
                var overwriteMsg = String.Format("A class xml file already exists for {0}. \n"
                                                    + "Click \"Yes\" to overwrite the existing class.\n"
                                                    + "Click \"No\" to save as a new class.\n"
                                                    + "Click \"Cancel\" to close this prompt without saving.", 
                                                    txbClassName.Text);
                result = MessageBox.Show(overwriteMsg, "Overwrite existing class or save as new class", 
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
            }

            // If the user wants to overwrite the class, try to save it
            if(result != DialogResult.Cancel)
            {
                var success = SaveClassXml(result == DialogResult.Yes);
                message = String.Format("Class {0} saved: {1} ({2})",
                    success ? "successfully" : "could not be",
                    txbClassName.Text, cmbClassMode.Text);
                if (success)
                {
                    // Update the existing class combo box
                    UpdateExistingClassList();
                }
            }
            else
            {
                message = "Class was not saved: " + txbClassName.Text;
            }

            // Show result message.
            MessageBox.Show(message);
        }

        /// <summary>
        /// Update the list of existing g2s class files.
        /// </summary>
        private void UpdateExistingClassList()
        {
            var list = classesImplemented.ClassList.Select(cls => String.Format("{0} - {1}", cls.SchemaMode.ToString(), cls.Name)).OrderBy(n => n);
            cmbEditClass.Items.Clear();
            // Add Default - All
            cmbEditClass.Items.Add(String.Format("{0} - {1}", classesImplemented.All.SchemaMode, classesImplemented.All.Name));
            // Add all known classes
            foreach(var item in list)
            {
                cmbEditClass.Items.Add(item);
            }
        }

        /// <summary>
        /// Save the g2s class xml file.
        /// </summary>
        /// <param name="overwrite">Boolean flag to overwrite existing class of the same name.</param>
        /// <returns>Boolean result of save.</returns>
        private bool SaveClassXml(bool overwrite)
        {
            #region Basic Class Info

            // Set the basic class info
            var tempSchema = (SchemaMode)Enum.Parse(typeof(SchemaMode), cmbClassMode.SelectedItem.ToString());
            var newClass = new ProtocolClass
            {
                Name = txbClassName.Text,
                Namespace = txbClassNamespace.Text,
                SchemaFile = txbClassSchemaFile.Text,
                Supported = chbClassSupported.Checked,
                ShowInFilter = chbClassFilter.Checked,
                SendResponses = chbClassSendResponses.Checked,
                SchemaMode = (cmbClassMode.SelectedIndex > -1 && Enum.IsDefined(typeof(SchemaMode), tempSchema))
                    ? tempSchema : SchemaMode.Default,
                HostOwnedDevice = chbHostOwned.Checked
            };

            #endregion Basic Class Info

            #region Namespace List

            // Get any existing or entered namespaces
            foreach(DataGridViewRow item in dgvNamespaces.Rows)
            {
                if(!string.IsNullOrEmpty(GetCellValue(item, NsPrefix.Index))
                   && !string.IsNullOrEmpty(GetCellValue(item, NsDeclaration.Index)))
                {
                    newClass.NamespaceList.Add(GetCellValue(item, NsPrefix.Index), GetCellValue(item, NsDeclaration.Index));
                }
            }

            // Fill in the namespace list from declarations in the class schema file
            var listOfSchemaFiles = new List<string>
            {
                Path.Combine(classesImplemented.SchemaPath, txbClassSchemaFile.Text)
            };
            // Get all schema file names from the requests
            listOfSchemaFiles.AddRange(from DataGridViewRow row in dgvRequests.Rows 
                                       select GetCellValue(row, RequestSchemaFile.Index) into rowSchemaFile 
                                       where !string.IsNullOrEmpty(rowSchemaFile) 
                                       select Path.Combine(classesImplemented.SchemaPath, rowSchemaFile));
            listOfSchemaFiles.AddRange(from DataGridViewRow row in dgvResponses.Rows
                                       select GetCellValue(row, RequestSchemaFile.Index) into rowSchemaFile
                                       where !string.IsNullOrEmpty(rowSchemaFile)
                                       select Path.Combine(classesImplemented.SchemaPath, rowSchemaFile));
            foreach(var xsdFile in listOfSchemaFiles)
            {
                if(File.Exists(xsdFile))
                {
                    var xmldoc = new XmlDocument();
                    xmldoc.Load(xsdFile);
                    if(xmldoc.DocumentElement != null && xmldoc.DocumentElement.HasAttributes)
                    {
                        foreach(var ns in xmldoc.DocumentElement.Attributes.Cast<XmlAttribute>()
                            .Where(ns => ns.Prefix == "xmlns" && ns.Name != "xmlns:xs"))
                        {
                            var key = ns.Name.Contains(':') ? ns.Name.Substring(ns.Name.IndexOf(':') + 1) : ns.Name;
                            if(!newClass.NamespaceList.ContainsKey(key))
                            {
                                newClass.NamespaceList.Add(key, ns.Value);
                            }
                        }
                    }
                }
            }

            // Update the DataGridView with namespaces
            dgvNamespaces.Rows.Clear();
            foreach(var kvp in newClass.NamespaceList.OrderBy(ns => ns.Key))
            {
                dgvNamespaces.Rows.Add(kvp.Key, kvp.Value);
            }

            #endregion Namespace List

            #region EgmRequest List

            // Get the request commands
            foreach(DataGridViewRow item in dgvRequests.Rows)
            {
                if(!string.IsNullOrEmpty(GetCellValue(item, HostRequest.Index)) 
                    && !string.IsNullOrEmpty(GetCellValue(item, RequestNamespace.Index)))
                {
                    tempSchema = (SchemaMode)Enum.Parse(typeof(SchemaMode), GetCellValue(item, RequestSchemaMode.Index));
                    var newRequest = new ProtocolRequest
                    {
                        Name = GetCellValue(item, HostRequest.Index),
                        EgmResponse = GetCellValue(item, EgmResponse.Index),
                        Namespace = GetCellValue(item, RequestNamespace.Index),
                        SchemaFile = GetCellValue(item, RequestSchemaFile.Index),
                        ShowInFilter = Boolean.Parse(GetCellValue(item, RequestFilter.Index)),
                        ShowInFilterResponse = Boolean.Parse(GetCellValue(item, EgmResponseFilter.Index)),
                        SchemaMode = (Enum.IsDefined(typeof(SchemaMode), tempSchema)) ? tempSchema : SchemaMode.Default
                    };
                    newClass.Requests.Add(newRequest);
                }
            }
            
            #endregion EgmRequest List

            #region Response List

            // Get the response commands
            foreach(DataGridViewRow item in dgvResponses.Rows)
            {
                if(!string.IsNullOrEmpty(GetCellValue(item, EgmRequest.Index))
                   && !string.IsNullOrEmpty(GetCellValue(item, HostResponse.Index))
                   && !string.IsNullOrEmpty(GetCellValue(item, ResponseNamespace.Index)))
                {
                    tempSchema = (SchemaMode)Enum.Parse(typeof(SchemaMode), GetCellValue(item, ResponseSchemaMode.Index));
                    var newResponse = new ProtocolResponse
                    {
                        EgmRequest = GetCellValue(item, EgmRequest.Index),
                        Name = GetCellValue(item, HostResponse.Index),
                        Namespace = GetCellValue(item, ResponseNamespace.Index),
                        SchemaFile = GetCellValue(item, ResponseSchemaFile.Index),
                        SendResponse = Boolean.Parse(GetCellValue(item, ResponseSend.Index)),
                        ShowInFilter = Boolean.Parse(GetCellValue(item, ResponseFilter.Index)),
                        ShowInFilterRequest = Boolean.Parse(GetCellValue(item, EgmRequestFilter.Index)),
                        ResponseXml = GetCellValue(item, ResponseXml.Index),
                        SchemaMode = (Enum.IsDefined(typeof(SchemaMode), tempSchema)) ? tempSchema : SchemaMode.Default
                    };
                    newClass.Responses.Add(newResponse);
                }
            }

            #endregion Response List

            #region Event List

            // Get the event list
            foreach(DataGridViewRow item in dgvEvents.Rows)
            {
                if (!string.IsNullOrEmpty(GetCellValue(item, EventCode.Index)))
                {
                    var newEvent = new ProtocolEvent
                    {
                        Name = GetCellValue(item, EventCode.Index),
                        Text = GetCellValue(item, EventText.Index)
                    };
                    newClass.Events.Add(newEvent);
                }
            }

            #endregion Event List

            #region Error List

            // Get the error list
            foreach(DataGridViewRow item in dgvErrors.Rows)
            {
                if(!string.IsNullOrEmpty(GetCellValue(item, ErrorCode.Index)))
                {
                    var newError = new ProtocolError
                    {
                        Name = GetCellValue(item, ErrorCode.Index),
                        ShowInFilter = Boolean.Parse(GetCellValue(item, ErrorFilter.Index)),
                    };
                    newClass.Errors.Add(newError);
                }
            }

            #endregion Error List

            #region Heartbeat

            // Get the host heartbeat command
            if(!string.IsNullOrEmpty(txbHeartbeat.Text))
            {
                newClass.Heartbeat = txbHeartbeat.Text;
            }

            #endregion Heartbeat

            #region Save class if not empty

            // Check if the basic information of the class was provided
            var success = !newClass.IsEmpty();
            // If so, create an XML file for the new class.
            if(success)
            {
                success = classesImplemented.SaveNewClassXml(newClass, overwrite);
            }

            #endregion Save class if not empty

            return success;
        }

        /// <summary>
        /// Populate the form with existing class data
        /// </summary>
        /// <param name="clsName">The name of the class to load.</param>
        /// <param name="schemaMode">The schema for the selected class.</param>
        private void PopulateForm(string clsName, string schemaMode)
        {
            // Store the current schema mode
            var currentSchema = classesImplemented.SchemaMode;
            // Update the current mode to the class's schema mode
            classesImplemented.SchemaMode = (SchemaMode)Enum.Parse(typeof(SchemaMode), schemaMode);

            // Exit if the class doesn't exist
            if(clsName != "all" && !classesImplemented.ContainsKey(clsName))
            {
                // Reset the schema mode
                classesImplemented.SchemaMode = currentSchema;
                return;
            }

            // Get the class object
            var g2sClass = clsName == "all" ? classesImplemented.All : classesImplemented[clsName];

            if(g2sClass != null)
            {
                #region Basic Class Info

                // Set the basic class info
                txbClassName.Text = g2sClass.Name;
                txbClassNamespace.Text = g2sClass.Namespace;
                txbClassSchemaFile.Text = g2sClass.SchemaFile;
                chbClassSupported.Checked = g2sClass.Supported;
                chbClassFilter.Checked = g2sClass.ShowInFilter;
                chbClassSendResponses.Checked = g2sClass.SendResponses;
                cmbClassMode.Text = Enum.GetName(typeof(SchemaMode), g2sClass.SchemaMode);
                chbHostOwned.Checked = g2sClass.HostOwnedDevice;

                #endregion Basic Class Info

                #region Namespace List

                // Set the namespace declaration list
                dgvNamespaces.Rows.Clear();
                foreach(var ns in g2sClass.NamespaceList.OrderBy(n => n.Key))
                {
                    dgvNamespaces.Rows.Add(ns.Key, ns.Value);
                }

                #endregion Namespace List

                #region EgmRequest List

                // Set the request commands
                dgvRequests.Rows.Clear();
                foreach(var request in g2sClass.Requests)
                {
                    dgvRequests.Rows.Add(request.Name, request.EgmResponse, request.Namespace, request.SchemaFile,
                        request.ShowInFilter, request.ShowInFilterResponse, Enum.GetName(typeof(SchemaMode), request.SchemaMode));
                }

                #endregion EgmRequest List

                #region Response List

                // Set the response commands
                dgvResponses.Rows.Clear();
                foreach(var response in g2sClass.Responses)
                {
                    dgvResponses.Rows.Add(response.EgmRequest, response.Name, response.Namespace, response.SchemaFile,
                        response.SendResponse, response.ShowInFilter, response.ShowInFilterRequest, response.ResponseXml, 
                        Enum.GetName(typeof(SchemaMode), response.SchemaMode));
                }

                #endregion Response List

                #region Event List

                // Set the event list
                dgvEvents.Rows.Clear();
                foreach(var eventItem in g2sClass.Events)
                {
                    dgvEvents.Rows.Add(eventItem.Name, eventItem.Text);
                }

                #endregion Event List

                #region Error List

                // Set the error list
                dgvErrors.Rows.Clear();
                foreach(var error in g2sClass.Errors)
                {
                    dgvErrors.Rows.Add(error.Name, error.ShowInFilter);
                }

                #endregion Error List

                #region Heartbeat

                // Set the host heartbeat command
                txbHeartbeat.Clear();
                if(g2sClass.HasHeartbeat())
                {
                    txbHeartbeat.Text = g2sClass.Heartbeat;
                }

                #endregion Heartbeat
            }

            // Reset the schema mode
            classesImplemented.SchemaMode = currentSchema;
        }

        /// <summary>
        /// Get the cell value of a row at the specified index.
        /// </summary>
        /// <param name="row">A DataGridViewRow.</param>
        /// <param name="index">The column index.</param>
        /// <returns>The string value contents of the cell.</returns>
        private static string GetCellValue(DataGridViewRow row, int index)
        {
            return row.Cells[index].EditedFormattedValue.ToString().Trim();
        }

        #endregion Private Methods
    }
}
