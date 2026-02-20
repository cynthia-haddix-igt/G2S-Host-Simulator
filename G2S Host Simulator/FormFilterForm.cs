using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using G2S_Host_Simulator.ProtocolObjects;

namespace G2S_Host_Simulator
{
    /// <summary>
    /// Configure the filter applied to commands shows in the Transactions pane.
    /// </summary>
    public partial class FormFilterForm : Form
    {
        #region Private Fields

        /// <summary>
        /// Instance of ProtocolImplemented object.
        /// </summary>
        private readonly ProtocolImplemented classesImplemented;

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Constructor
        /// </summary>
        public FormFilterForm()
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

            Init();
        }

        #endregion Public Methods

        #region Private Methods

        /// <summary>
        /// Initialize the form by loading the current saved command filter from "filtered commands.xml" into the treeview.
        /// </summary>
        private void Init()
        {
            bool allIndeterminate = false;
            treeViewResponses.isIndeterminateOk = false;

            // Add "all" to the top of the tree
            var root = treeViewResponses.AddTreeNode(treeViewResponses.Nodes, "all", 0, 
                classesImplemented.All.ShowInFilter ? CheckBoxState.Checked : CheckBoxState.Unchecked);

            var listOfClasses = classesImplemented.ClassesInCurrentMode();
            // Add g2sAck, APE, and APX items to a Misc class
            listOfClasses.Insert(0, classesImplemented.All);
            listOfClasses[0].Name = "Misc";

            // Add each class to the tree
            foreach(var clsItem in listOfClasses)
            {
                bool classIndeterminate = true;

                // Create a list of all EGM and host commands
                var listOfCommands = new List<Command>();
                foreach(var item in clsItem.Requests)
                {
                    listOfCommands.Add( new Command(item.Name, item.ShowInFilter) );
                    listOfCommands.Add( new Command(item.EgmResponse, item.ShowInFilterResponse) );
                    classIndeterminate = classIndeterminate && item.ShowInFilter && item.ShowInFilterResponse;
                }
                foreach(var item in clsItem.Responses)
                {
                    listOfCommands.Add( new Command(item.Name, item.ShowInFilter));
                    listOfCommands.Add( new Command(item.EgmRequest, item.ShowInFilterRequest));
                    classIndeterminate = classIndeterminate && item.ShowInFilter && item.ShowInFilterRequest;
                }
                
                TreeNode clsNode = treeViewResponses.AddTreeNode(root.Nodes, clsItem.Name, 0,
                    (!classIndeterminate) 
                        ? CheckBoxState.Indeterminate 
                        : (clsItem.ShowInFilter) 
                            ? CheckBoxState.Checked 
                            : CheckBoxState.Unchecked);
                allIndeterminate = allIndeterminate || !classIndeterminate;

                // Add sorted, unique commands to the tree
                foreach(var item in listOfCommands.Distinct().OrderBy(c => c.Name).Where(item => !String.IsNullOrEmpty(item.Name)))
                {
                    AddTreeNode(clsNode.Nodes, item.Name, item.Show);
                }

                // Add errors to the tree
                foreach(var errItem in clsItem.Errors)
                {
                    AddTreeNode(clsNode.Nodes, errItem.Name, errItem.ShowInFilter);
                }
            }

            // If a subitem is unchecked, set All to indeterminate
            if(allIndeterminate)
            {
                treeViewResponses.SetTreeNodeState(root, CheckBoxState.Indeterminate);
            }
            treeViewResponses.Nodes[0].Nodes[0].EnsureVisible();
        }

        /// <summary>
        /// Add a TreeNode to the collection of the provided name and CheckBoxState.
        /// </summary>
        /// <param name="parent">The TreeNodeCollection to which to add the tree node.</param>
        /// <param name="childName">The name of the child node.</param>
        /// <param name="childShowInFilter">Boolean value if the node is checked.</param>
        private void AddTreeNode(TreeNodeCollection parent, string childName, bool childShowInFilter)
        {
            treeViewResponses.AddTreeNode(parent, childName, 0,
                childShowInFilter ? CheckBoxState.Checked : CheckBoxState.Unchecked);
        }

        /// <summary>
        /// Save the current filter to the ClassesImplemented and their respective xml files.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonApplyClick(object sender, EventArgs e)
        {
            SaveFilteredTransactions();
            treeViewResponses.Nodes.Clear();
            DialogResult = DialogResult.OK;
        }

        /// <summary>
        /// Save the check values of filtered transactions.
        /// </summary>
        private void SaveFilteredTransactions()
        {
            // Update the "all" file
            CheckBoxState nodeState = treeViewResponses.GetTreeNodeState(treeViewResponses.Nodes[0].FirstNode);
            var nodeChecked = (nodeState == CheckBoxState.Checked);
            classesImplemented.UpdateFilterState("all", nodeChecked);

            classesImplemented.All.Name = "all";
            
            // Update each class file
            foreach(TreeNode tvNode in treeViewResponses.Nodes[0].Nodes)
            {
                nodeState = treeViewResponses.GetTreeNodeState(tvNode);
                nodeChecked = nodeState == CheckBoxState.Checked;
                classesImplemented.UpdateFilterState(tvNode.Text, nodeChecked);
                foreach(TreeNode tvChildNode in tvNode.Nodes)
                {
                    var clsName = (tvNode.Text == "Misc") ? "All" : tvNode.Text;
                    nodeState = treeViewResponses.GetTreeNodeState(tvChildNode);
                    nodeChecked = (nodeState == CheckBoxState.Checked);
                    classesImplemented.UpdateFilterState(tvChildNode.Text, nodeChecked, clsName);
                }
            }
            // Save only the classes that had changes.
            classesImplemented.SaveClassXml(true);
        }

        #endregion Private Methods

        #region Helper Classes

        /// <summary>
        /// Data type of name and boolean Show value.
        /// </summary>
        public struct Command
        {
            /// <summary>
            /// The name of the command.
            /// </summary>
            public string Name;

            /// <summary>
            /// Boolean value to show the command in filtered transactions.
            /// </summary>
            public bool Show;

            /// <summary>
            /// Constructor.
            /// </summary>
            /// <param name="name">The name of the command.</param>
            /// <param name="show">Boolean value to show the command in filtered transactions.</param>
            public Command(string name, bool show)
            {
                Name = name;
                Show = show;
            }
        }

        #endregion Helper Classes
    }
}
