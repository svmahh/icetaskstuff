using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI_DBH_dialogue_Viewer
{
    class Dialogue
    {
        int sortOrder;
        string Dialogue_ID;
        string Content;

        public Dialogue next;
        public Dialogue previous;

        public Dialogue(int sortOrder, string Dialogue_ID, string content)
        {
            this.sortOrder = sortOrder;
            this.Dialogue_ID = Dialogue_ID;
            this.Content = content;
        }

        public override string ToString()
        {
            return $"{sortOrder}, {Dialogue_ID}, {Content}";
        }

    }
}
