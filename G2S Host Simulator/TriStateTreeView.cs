using System.Runtime.InteropServices;
using System.Windows.Forms;

enum CheckBoxState {
    None = 0,
    Unchecked = 1,
    Checked = 2,
    Indeterminate = 3,
}

/// <summary>
/// Source code downloaded from http://www.codeproject.com/KB/cpp/vbnettristatechkbox.aspx.
/// </summary>
class TriStateTreeView : TreeView
{
    public bool isIndeterminateOk = true;
    //  Messages
    private const int TV_FIRST = 4352;
    private const int TVM_SETIMAGELIST = (TV_FIRST + 9);
    private const int TVM_GETITEM = (TV_FIRST + 12);
    private const int TVM_SETITEM = (TV_FIRST + 13);
    private const int TVM_HITTEST = (TV_FIRST + 17);

    //  TVM_SETIMAGELIST image list kind
    private const int TVSIL_STATE = 2;

    // TVITEM.mask flags
    private const int TVIF_STATE = 8;
    private const int TVIF_HANDLE = 16;

    // TVITEM.state flags
    public const int TVIS_STATEIMAGEMASK = 61440;

    // TVHITTESTINFO.flags flags
    public const int TVHT_ONITEMSTATEICON = 64;

    //  ImageList Images Indexes
    private const int m_IMG_CHECKBOX_NONE = 0;
    private const int m_IMG_CHECKBOX_UNCHECKED = 1;
    private const int m_IMG_CHECKBOX_CHECKED = 2;
    private const int m_IMG_CHECKBOX_INDETERMINATE = 3;

    internal TriStateTreeView(ImageList ctlStateImageList) {
        //  Set the state image list
        System.IntPtr iResult = SendMessage(Handle, TVM_SETIMAGELIST, (System.IntPtr)TVSIL_STATE, ctlStateImageList.Handle);
    }

    [DllImport("user32.dll", EntryPoint = "SendMessageA")]
    private static extern System.IntPtr SendMessage(System.IntPtr hwnd, uint wMsg, System.IntPtr wParam, System.IntPtr lParam);

    [DllImport("user32.dll", EntryPoint = "SendMessageA")]
    private static extern System.IntPtr SendMessage(System.IntPtr hwnd, uint wMsg, System.IntPtr wParam, ref TVITEM lParam);

    [DllImport("user32.dll", EntryPoint = "SendMessageA")]
    private static extern System.IntPtr SendMessage(System.IntPtr hwnd, uint wMsg, System.IntPtr wParam, ref TVHITTESTINFO lParam);

    private void SetTreeNodeAndChildrenStateRecursively(TreeNode objTreeNode, CheckBoxState eCheckBoxState) {
        if (!(objTreeNode == null)) {
            SetTreeNodeState(objTreeNode, eCheckBoxState);
            foreach (TreeNode objChildTreeNode in objTreeNode.Nodes) {
                SetTreeNodeAndChildrenStateRecursively(objChildTreeNode, eCheckBoxState);
            }
        }
    }

    private void SetParentTreeNodeStateRecursively(TreeNode objParentTreeNode) {
        CheckBoxState eCheckBoxState;
        bool bAllChildrenChecked = true;
        bool bAllChildrenUnchecked = true;
        if (!(objParentTreeNode == null)) {
            if ((GetTreeNodeState(objParentTreeNode) != CheckBoxState.None)) {
                foreach (TreeNode objTreeNode in objParentTreeNode.Nodes) {
                    eCheckBoxState = GetTreeNodeState(objTreeNode);
                    switch (eCheckBoxState) {
                        case CheckBoxState.Checked:
                            bAllChildrenUnchecked = false;
                            break;
                        case CheckBoxState.Indeterminate:
                            bAllChildrenUnchecked = false;
                            bAllChildrenChecked = false;
                            break;
                        case CheckBoxState.Unchecked:
                            bAllChildrenChecked = false;
                            break;
                    }
                    if (((bAllChildrenChecked == false) && (bAllChildrenUnchecked == false))) {
                        //  This is an optimization
                        break;
                    }
                }
                if (bAllChildrenChecked)
                    SetTreeNodeState(objParentTreeNode, CheckBoxState.Checked);
                else if (bAllChildrenUnchecked)
                    SetTreeNodeState(objParentTreeNode, CheckBoxState.Unchecked);
                else
                    SetTreeNodeState(objParentTreeNode, CheckBoxState.Indeterminate);
                //  Enter in recursion
                if (!(objParentTreeNode.Parent == null))
                    SetParentTreeNodeStateRecursively(objParentTreeNode.Parent);
            }
        }
    }

    delegate CheckBoxState getTreeNodeState(TreeNode objTreeNode);
    internal CheckBoxState GetTreeNodeState(TreeNode objTreeNode) {
        if (this.InvokeRequired) {
            getTreeNodeState d = new getTreeNodeState(GetTreeNodeState);
            return (CheckBoxState)this.Invoke(d, new object[] { objTreeNode });
            //d = null;
        }
        else
        {
            CheckBoxState eCheckBoxState = CheckBoxState.None;
            TVITEM tTVITEM = new TVITEM();
            uint iState;
            System.IntPtr iResult;
            tTVITEM.mask = (TVIF_HANDLE | TVIF_STATE);
            tTVITEM.hItem = objTreeNode.Handle;
            tTVITEM.stateMask = TVIS_STATEIMAGEMASK;
            tTVITEM.state = 0;
            iResult = SendMessage(this.Handle, TVM_GETITEM, System.IntPtr.Zero, ref tTVITEM);
            if ((iResult != System.IntPtr.Zero))
            {
                iState = tTVITEM.state;
                //  State image index in bits 12..15
                iState = iState / 4095;

                switch (iState) {
                    case m_IMG_CHECKBOX_NONE:
                        eCheckBoxState = CheckBoxState.None;
                        break;
                    case m_IMG_CHECKBOX_UNCHECKED:
                        eCheckBoxState = CheckBoxState.Unchecked;
                        break;
                    case m_IMG_CHECKBOX_CHECKED:
                        eCheckBoxState = CheckBoxState.Checked;
                        break;
                    case m_IMG_CHECKBOX_INDETERMINATE:
                        eCheckBoxState = CheckBoxState.Indeterminate;
                        break;
                }
            }
            return eCheckBoxState;
        }
    }

    internal void SetTreeNodeState(TreeNode objTreeNode, CheckBoxState eCheckBoxState) {
        uint iImageIndex = 1;
        TVITEM tTVITEM = new TVITEM();
        //int iState;
        System.IntPtr iResult;
        if (!(objTreeNode == null)) {
            switch (eCheckBoxState) {
                case CheckBoxState.None:
                    iImageIndex = m_IMG_CHECKBOX_NONE;
                    break;
                case CheckBoxState.Unchecked:
                    iImageIndex = m_IMG_CHECKBOX_UNCHECKED;
                    break;
                case CheckBoxState.Checked:
                    iImageIndex = m_IMG_CHECKBOX_CHECKED;
                    break;
                case CheckBoxState.Indeterminate:
                    iImageIndex = m_IMG_CHECKBOX_INDETERMINATE;
                    break;
            }
            tTVITEM.mask = (TVIF_HANDLE | TVIF_STATE);
            tTVITEM.hItem = objTreeNode.Handle;
            tTVITEM.stateMask = TVIS_STATEIMAGEMASK;
            //  State image index in bits 12..15
            tTVITEM.state = (iImageIndex * 4096);
            iResult = SendMessage(this.Handle, TVM_SETITEM, System.IntPtr.Zero, ref tTVITEM);
        }
    }

    private void ToggleTreeNodeState(TreeNode objTreeNode) {
        CheckBoxState eCheckBoxState;
        eCheckBoxState = GetTreeNodeState(objTreeNode);
        this.BeginUpdate();
        switch (eCheckBoxState) {
            case CheckBoxState.Unchecked:
                SetTreeNodeAndChildrenStateRecursively(objTreeNode, CheckBoxState.Checked);
                SetParentTreeNodeStateRecursively(objTreeNode.Parent);
                break;
            case CheckBoxState.Checked:
                SetTreeNodeAndChildrenStateRecursively(objTreeNode, isIndeterminateOk?
                   CheckBoxState.Indeterminate: CheckBoxState.Unchecked);
                SetParentTreeNodeStateRecursively(objTreeNode.Parent);
                break;
            case CheckBoxState.Indeterminate:
                SetTreeNodeAndChildrenStateRecursively(objTreeNode, CheckBoxState.Unchecked);
                SetParentTreeNodeStateRecursively(objTreeNode.Parent);
                break;
        }
        this.EndUpdate();
    }

    private TreeNode GetTreeNodeHitAtCheckBoxByScreenPosition(int iXScreenPos, int iYScreenPos) {
        System.Drawing.Point objClientPoint;
        TreeNode objTreeNode;
        objClientPoint = this.PointToClient(new System.Drawing.Point(iXScreenPos, iYScreenPos));
        objTreeNode = this.GetTreeNodeHitAtCheckBoxByClientPosition(objClientPoint.X, objClientPoint.Y);
        return objTreeNode;
    }

    private TreeNode GetTreeNodeHitAtCheckBoxByClientPosition(int iXClientPos, int iYClientPos) {
        TreeNode objTreeNode = null;
        System.IntPtr iTreeNodeHandle;
        TVHITTESTINFO tTVHITTESTINFO = new TVHITTESTINFO();
        //  Get the hit info
        tTVHITTESTINFO.pt.x = iXClientPos;
        tTVHITTESTINFO.pt.y = iYClientPos;
        iTreeNodeHandle = SendMessage(Handle, TVM_HITTEST, System.IntPtr.Zero, ref tTVHITTESTINFO);
        //  Check if it has clicked on an item
        if ((iTreeNodeHandle != System.IntPtr.Zero)) {
            //  Check if it has clicked on the state image of the item
            if (((tTVHITTESTINFO.flags & TVHT_ONITEMSTATEICON) != 0)) {
                objTreeNode = TreeNode.FromHandle(this, iTreeNodeHandle);
            }
        }
        return objTreeNode;
    }

    protected override void OnMouseUp(MouseEventArgs e) 
    {
        base.OnMouseUp(e);
        TreeNode objTreeNode = GetTreeNodeHitAtCheckBoxByClientPosition(e.X, e.Y);
        if (objTreeNode != null) 
        {
            ToggleTreeNodeState(objTreeNode);
            base.OnAfterCheck(new TreeViewEventArgs(objTreeNode));
        }
    }

    protected override void OnKeyUp(KeyEventArgs e) 
    {
        base.OnKeyUp(e);
        if ((e.KeyCode == Keys.Space)) 
        {
            if (SelectedNode != null) 
            {
                ToggleTreeNodeState(SelectedNode);
                base.OnAfterCheck(new TreeViewEventArgs(SelectedNode));
            }
        }
    }

    internal TreeNode AddTreeNode(TreeNodeCollection colNodes, string sNodeText, int iImageIndex, CheckBoxState eCheckBoxState) {
        TreeNode objTreeNode;
        objTreeNode = new TreeNode(sNodeText);
        objTreeNode.ImageIndex = iImageIndex;
        objTreeNode.SelectedImageIndex = iImageIndex;
        colNodes.Add(objTreeNode);
        this.SetTreeNodeState(objTreeNode, eCheckBoxState);
        return objTreeNode;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct TVITEM
    {
        public uint mask;
        public System.IntPtr hItem;
        public uint state;
        public uint stateMask;
        public System.IntPtr pszText;
        public int cchTextMax;
        public int iImage;
        public int iSelectedImage;
        public int cChildren;
        public System.IntPtr lParam;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINTAPI {
        public int x;
        public int y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct TVHITTESTINFO {
        public POINTAPI pt;
        public uint flags;
        public System.IntPtr hItem;
    }
}
