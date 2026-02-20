using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml;
using G2S_Host_Simulator.ProtocolObjects;

namespace G2S_Host_Simulator
{
    public partial class FormSupportedClasses : Form
    {
        #region Private Fields
        
        /// <summary>
        /// Reference to the ProtocolImplemented object.
        /// </summary>
        private readonly ProtocolImplemented classesImplemented;

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Constructor.
        /// </summary>
        public FormSupportedClasses()
        {
            InitializeComponent();
            
            // The treeViewResponses has to be instantiated after the StateImageList and before the tableLayoutPanel1. However, VS2005
            // rearranges the order of StateImageList, tableLayoutPanel1, and treeViewResponses and removes the instantiation line.
            treeViewResponses = new TriStateTreeView(StateImageList);
            tableLayoutPanel1.Controls.Add(treeViewResponses, 0, 0);
            treeViewResponses.Dock = DockStyle.Fill;
            treeViewResponses.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            treeViewResponses.HideSelection = false;
            treeViewResponses.Location = new System.Drawing.Point(0, 0);
            treeViewResponses.Margin = new Padding(0);
            treeViewResponses.Name = "treeViewResponses";
            treeViewResponses.Size = new System.Drawing.Size(300, 98);
            treeViewResponses.TabIndex = 1;

            // Get the ProtocolImplemented instance
            classesImplemented = ProtocolImplemented.Instance;

            // Initialize tree view
            treeViewResponses.isIndeterminateOk = false;

            var root = treeViewResponses.AddTreeNode(treeViewResponses.Nodes, "all", 0,
                classesImplemented.All.Supported ? CheckBoxState.Checked : CheckBoxState.Unchecked);
            // Loop through each supported class
            foreach(var cls in classesImplemented.ClassesInCurrentMode())
            {
                // Add the class to the treeview
                treeViewResponses.AddTreeNode(root.Nodes, cls.Name, 0,
                    cls.Supported ? CheckBoxState.Checked : CheckBoxState.Unchecked);
            }
            treeViewResponses.Nodes[0].EnsureVisible();
            treeViewResponses.ExpandAll();
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Update the ClassesImplemented instance and save any changed class files.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonApplyClick(object sender, EventArgs e)
        {
            var treeNodeList = treeViewResponses.Nodes[0].Nodes;
            foreach (TreeNode tNode in treeNodeList)
            {
                classesImplemented.UpdateSupportedClass(tNode.Text, treeViewResponses.GetTreeNodeState(tNode) == CheckBoxState.Checked);
            }
            // Save only the classes that had changes.
            classesImplemented.SaveClassXml(true);
            treeViewResponses.Nodes.Clear();
        }

        #endregion Private Methods
    }
}
