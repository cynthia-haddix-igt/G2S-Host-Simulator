using System;

namespace XMLEditor {
    // 'suppress' the beep when any of the listed keys are pressed
    class mytreeview : System.Windows.Forms.TreeView {
        public mytreeview() { }
        protected override void OnKeyDown(System.Windows.Forms.KeyEventArgs e) {
            if (e.Alt && (e.KeyCode == System.Windows.Forms.Keys.E || 
                          e.KeyCode == System.Windows.Forms.Keys.Add ||
                          e.KeyCode == System.Windows.Forms.Keys.Subtract))
                e.SuppressKeyPress = true;
            base.OnKeyDown(e);
        }
    }
}
