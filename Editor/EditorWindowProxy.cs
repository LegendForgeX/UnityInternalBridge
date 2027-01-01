using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

namespace LegendForgeX.InternalAPIEditorBridge
{
    public static class EditorWindowProxy 
    {

        public static Rect ParentWindowPos(this EditorWindow editorWindow)
        {
            return editorWindow.m_Parent.window.position;
        }


        public static EditorWindow CurrentWindow
        {
            get
            {
                HostView hostView = GUIView.current as HostView;
                if (hostView != null)
                {
                    return hostView.actualView;
                }

                return null;
            }
        }

    }
}
