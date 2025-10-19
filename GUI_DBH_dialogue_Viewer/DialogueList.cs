using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GUI_DBH_dialogue_Viewer
{
    class DialogueList
    {
        public Dialogue Head;
        public void Add(int sortOrder, string Dialogue_ID, string content)
        {
            if (sortOrder == null)
            {
                return;
            }
            else if (Head == null)
            {
                Head = new Dialogue(sortOrder,Dialogue_ID,content);
                return;
            }
            else
            {
                Dialogue n = new Dialogue(sortOrder,Dialogue_ID,content);
                Dialogue current = Head;
                while (current.next != null)
                {
                    current = current.next;
                }
                n.previous = current;
                current.next = n;
            }
        }
    }
}
