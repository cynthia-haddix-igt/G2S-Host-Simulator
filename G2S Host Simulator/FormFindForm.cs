using System;
using System.Windows.Forms;

namespace G2S_Host_Simulator
{
    public partial class FormFindForm : Form
    {
        private int x = 0;              // current row search index
        private int y = 0;              // current column search index
        private int tempIndex = 0;      // previously found index
        private int currentIndex = 0;   // currently selected index
      
        private ListView listView = new ListView();
        private string findFormTitle;
        private string textSearch;

        public G2SHostSimMainForm mainForm;
       
        public ListView ListView
        {
            get { return listView; }
            set { listView = value; }
        }

        public string FindFormTitle
        {
            get { return findFormTitle; }
            set { findFormTitle = value; }
        }

        public FormFindForm()
        {
            InitializeComponent();
        }

        //contructor to get listView and Find form title
        public FormFindForm(ListView myListView, string myFindFormTitle)
        {
            ListView = myListView;
            FindFormTitle = myFindFormTitle;
            InitializeComponent();
            this.Text = FindFormTitle;
        }
        
        //event that searches forward when the Next button is pressed
        private void findNextButton_Click(object sender, EventArgs e)
        {
            if (findComboBox.Text != "")
            {
                textSearch = findComboBox.Text; //save the text to be searched for

                for (int i = 0; i < findComboBox.Items.Count; i++)
                {
                    if (findComboBox.Items[i].ToString() == findComboBox.Text)
                    {
                        findComboBox.Items.RemoveAt(i); //remove text from the original index in the list
                        mainForm.SearchList.RemoveAt(i);
                    }
                }

                findComboBox.Items.Insert(0, textSearch); //insert text to the top of the list
                mainForm.SearchList.Insert(0, textSearch);
                findComboBox.Text = textSearch; //make sure text is not erased from the combo box
            }
        
            if (ListView.SelectedItems.Count > 0)
            {
                currentIndex = ListView.SelectedIndices[0];
                ListView.SelectedItems.Clear();
                ListView.Items[tempIndex].Selected = false;
               
                if (currentIndex == 0 || x <= 0)
                    x = currentIndex + 1;
                if (currentIndex != tempIndex)
                    x = currentIndex + 1;
                if (currentIndex == ListView.Items.Count - 1 || x == ListView.Items.Count)
                    x = 0;
   
                //debug
                label2.Text = "x:   "+ x + " currentIndex:   " + currentIndex + " tempIndex:   " + tempIndex;

               while (x < ListView.Items.Count)
               {
                   for (y = 0; y <= ListView.Items[x].SubItems.Count - 1; y++)
                   { 
                       if (ListView.Items[x].SubItems[y].Text.ToLower().Contains(findComboBox.Text.ToLower()))
                       {
                           ListView.Items[x].Selected = true;
                           ListView.Items[x].EnsureVisible();
                           tempIndex = x;
                           x++;
                           return;
                       }
                   }
                   x++;                 
                }

                MessageBox.Show("Search is complete! Press Previous or Next to continue searching...", "Message"); 

                if (ListView.SelectedItems.Count == 0)
                {
                    ListView.Items[currentIndex].Selected = true;
                    ListView.Items[currentIndex].EnsureVisible();
                }
            }
            else
                MessageBox.Show("Select an item in the list!", "Warning!");
        }

        //event that searches backward when the Previous button is pressed
        private void findPreviousButton_Click(object sender, EventArgs e)
        {
            if (findComboBox.Text != "")
            {
                textSearch = findComboBox.Text; //save the text to be searched for

                for (int i = 0; i < findComboBox.Items.Count; i++)
                {
                    if (findComboBox.Items[i].ToString() == findComboBox.Text)
                    { 
                        findComboBox.Items.RemoveAt(i); //remove text from the original index in the list
                        mainForm.SearchList.RemoveAt(i);
                    }
                }

                findComboBox.Items.Insert(0, textSearch); //insert text to the top of the list
                mainForm.SearchList.Insert(0, textSearch);
                findComboBox.Text = textSearch; //make sure text is not erased from the combo box
            }

            if (ListView.SelectedItems.Count > 0)
            {         
                currentIndex = ListView.SelectedIndices[0];
                ListView.SelectedItems.Clear();
                ListView.Items[tempIndex].Selected = false;
  
                if (currentIndex != tempIndex)
                    x = currentIndex - 1;
                if (currentIndex == 0 || x <= 0)
                    x = ListView.Items.Count - 1;
                if (currentIndex >= ListView.Items.Count - 1 || x >= ListView.Items.Count)
                    x = currentIndex - 1;

                //debug
                label2.Text = "x: " + x + " currentIndex: " + currentIndex + " tempIndex: " + tempIndex;

                while (x >= 0)
                {
                    for (y = 0; y <= ListView.Items[x].SubItems.Count - 1; y++)
                    {
                        if (ListView.Items[x].SubItems[y].Text.ToLower().Contains(findComboBox.Text.ToLower()))
                        {
                            ListView.Items[x].Selected = true;
                            ListView.Items[x].EnsureVisible();
                            tempIndex = x;
                            x--;
                            return;
                        }
                    }
                    x--;
                }
                

                MessageBox.Show("Search is complete! Press Previous or Next to continue searching...", "Message"); 

                if (ListView.SelectedItems.Count == 0)
                {
                    ListView.Items[currentIndex].Selected = true;
                    ListView.Items[currentIndex].EnsureVisible();
                }
            }
            else
                MessageBox.Show("Select an item in the list!", "Warning!");
        }

        //event to focus the mouse cursor on the findComboBox
        private void FormFindForm_Activated(object sender, EventArgs e)
        {
            findComboBox.Focus();
        }

        //set the current value of x to the currently selected row index
        private void findComboBox_TextChanged(object sender, EventArgs e)
        {
            x = currentIndex;
        }

        //displays the list of words searched by the user everytime the Find form loads
        private void FormFindForm_Load(object sender, EventArgs e)
        {
            if (mainForm.SearchList != null)
                findComboBox.Items.AddRange(mainForm.SearchList.ToArray());
        }
    }
}
