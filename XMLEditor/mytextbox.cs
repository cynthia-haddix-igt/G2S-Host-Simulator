using System;

namespace XMLEditor {
    // 'suppress' the beep when any of the listed keys are pressed
    class mytextbox : System.Windows.Forms.TextBox {
        public mytextbox() { }

        protected override void OnKeyDown(System.Windows.Forms.KeyEventArgs e) {
            if (e.KeyCode == System.Windows.Forms.Keys.Enter || e.KeyCode == System.Windows.Forms.Keys.Escape)
                e.SuppressKeyPress = true;
            base.OnKeyDown(e);
        }
    }
}
