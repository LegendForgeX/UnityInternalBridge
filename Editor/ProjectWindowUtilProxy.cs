using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;


namespace LegendForgeX.InternalAPIEditorBridge
{
    public class ProjectWindowUtilProxy
    {

        public static string GetActiveFolderPath()
        {
            return ProjectWindowUtil.GetActiveFolderPath();
        }

    }

}