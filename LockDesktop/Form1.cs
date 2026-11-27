// http://geekswithblogs.net/aghausman/archive/2009/04/26/disable-special-keys-in-win-app-c.aspx

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
// key filter >>
using System.Diagnostics;   
using System.Runtime.InteropServices;
// key filter <<
namespace LockDesktop
{
    public partial class Form1 : Form
    {
        #region KeyFilter
        // Structure contain information about low-level keyboard input event   
        [StructLayout(LayoutKind.Sequential)]   
        private struct KBDLLHOOKSTRUCT
        {
            public Keys key;   
            public int scanCode;
            public int flags;
            public int time; 
            public IntPtr extra;
        }
        //System level functions to be used for hook and unhook keyboard input  
        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);  
        
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]  
        private static extern IntPtr SetWindowsHookEx(int id, LowLevelKeyboardProc callback, IntPtr hMod, uint dwThreadId);  
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]  
        private static extern bool UnhookWindowsHookEx(IntPtr hook);  
        
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]  
        private static extern IntPtr CallNextHookEx(IntPtr hook, int nCode, IntPtr wp, IntPtr lp);  
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]  
        private static extern IntPtr GetModuleHandle(string name);   
        [DllImport("user32.dll", CharSet = CharSet.Auto)]  
        private static extern short GetAsyncKeyState(Keys key);  
        
        //Declaring Global objects  
        private IntPtr ptrHook;  
        private LowLevelKeyboardProc objKeyboardProcess;
        private Keys _hotKey = Keys.I;

        #endregion

        public Form1()
        {
            // FK >>
            ProcessModule objCurrentModule = Process.GetCurrentProcess().MainModule; //Get Current Module   
            objKeyboardProcess = new LowLevelKeyboardProc(captureKey); 
            //Assign callback function each time keyboard process   
            ptrHook = SetWindowsHookEx(13, objKeyboardProcess, GetModuleHandle(objCurrentModule.ModuleName), 0); //Setting Hook of Keyboard Process for current module     
            // FK <<

            InitializeComponent();

            this.Load += new EventHandler(Form1_Load);
        }

        void Form1_Load(object sender, EventArgs e)
        {

            label1.Text = string.Format(label1.Text, _hotKey);
            this.KeyPreview = true;

            this.SuspendLayout();
            this.BringToFront();

            // move "X" to center of screen >>
            Point centerOfScreen = new Point(SystemInformation.VirtualScreen.Width / 2,
                SystemInformation.VirtualScreen.Height / 2);

            labelX.Location = new Point(centerOfScreen.X - (labelX.Size.Width / 2),
                centerOfScreen.Y - (labelX.Size.Height / 2));
            // move "X" to center of screen <<

            this.Refresh();
            this.SuspendLayout();

            this.KeyPress += new KeyPressEventHandler(Form1_KeyPress);
            this.KeyDown += new KeyEventHandler(Form1_KeyDown);

            //textBoxUnlock.KeyDown += new KeyEventHandler(textBoxUnlock_KeyDown);
            //textBoxUnlock.Visible = false;
        }

        private void textBoxUnlock_KeyDown(object sender, KeyEventArgs e)
        {

            if(e.KeyCode==Keys.Enter)
            {
                this.Close();
            }
        }

        PswdEnter _frm = new PswdEnter();
        //private bool _isShow;
        private void CloseForm()
        {
            if (_frm.IsDisposed || !_frm.Visible)
            {
                _frm = new PswdEnter();
                //_frm = new PswdEnter();
                //textBoxUnlock.Visible = true;
                //PswdEnter frm = new PswdEnter();
                _frm.TopMost = true;
                //frm.Parent = this;
                _frm.ShowDialog();
                if (_frm.DialogResult == DialogResult.OK)
                {
                    //_frm.Dispose();
                    //_isShow = true;
                    this.Close();
                } else
                    _frm.Dispose();
            }
            //this.Close();
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(_hotKey))
            {
                //MessageBox.Show(_hotKey.ToString());
            }
            e.Handled = true;

        }

        void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            //if (
            //    e.KeyCode == Keys.Control
            //    && e.KeyCode == Keys.Shift
            //    && e.KeyCode == Keys.Q)
            //{
            //    this.Close();
            //}

            e.Handled = true;
        }

        

        // FK >>
        private IntPtr captureKey(int nCode, IntPtr wp, IntPtr lp)
        {

            //if (this.ActiveControl == textBoxUnlock)
            //    return (IntPtr)1;

            if (nCode >= 0)
            {
                
                KBDLLHOOKSTRUCT objKeyInfo = (KBDLLHOOKSTRUCT) Marshal.PtrToStructure(lp, typeof (KBDLLHOOKSTRUCT));
                labelShowKeys.Text = objKeyInfo.key.ToString();
                if (objKeyInfo.key == Keys.RWin || objKeyInfo.key == Keys.LWin // Disabling Windows keys   
                    || objKeyInfo.key == Keys.Escape
                    || objKeyInfo.key == Keys.Tab
                    || objKeyInfo.key == Keys.Space
                    )
                {

                    labelShowKeys.Text += " disabled";
                    return (IntPtr) 1;
                }
                
                if(objKeyInfo.key == _hotKey)
                {

                    CloseForm();
                }
            }
            return CallNextHookEx(ptrHook, nCode, wp, lp);
        }

        
        /// <summary>   
        /// Clean up any resources being used.   
        /// </summary>   
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>  
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (ptrHook != IntPtr.Zero)
            {
                UnhookWindowsHookEx(ptrHook);
                ptrHook = IntPtr.Zero;
            }
            base.Dispose(disposing);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
        // FK <<


        

       
    }
}
