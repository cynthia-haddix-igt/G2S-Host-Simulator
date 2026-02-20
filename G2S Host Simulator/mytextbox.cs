using System;


namespace G2S_Host_Simulator {
    class mytextbox : System.Windows.Forms.TextBox {
        public mytextbox() { }

        /// <summary>
        /// Suppresses the Enter key to prevent the beep sound when the user presses the Enter key in the textbox.
        /// </summary>
        protected override void OnKeyDown(System.Windows.Forms.KeyEventArgs e) {
            if (e.KeyCode == System.Windows.Forms.Keys.Enter) {
                e.SuppressKeyPress = true;
                this.Parent.Focus();
            }
            base.OnKeyUp(e);
        }
    }
}
