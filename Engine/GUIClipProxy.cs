using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LegendForgeX.InternalAPIEngineBridge
{
    public class GUIClipProxy
    {

        public static Matrix4x4 GetMatrix()
        {
            return GUIClip.GetMatrix();
        }

        public static void SetMatrix(Matrix4x4 matrix)
        {
            GUIClip.SetMatrix(matrix);
        }

        public static Vector2 Clip(Vector2 absolutePos)
        {
            return GUIClip.Clip(absolutePos);
        }

        public static int Internal_GetCount()
        {
            return GUIClip.Internal_GetCount();
        }


        /// <summary>
        /// 对于当前GUIClip的Rect，我们可以使用GUIClip.topmostRect获取的绝对坐标。
        /// </summary>
        /// <returns></returns>
        public static Rect TopRect_Absolute => GUIClip.topmostRect;


        /// <summary>
        /// GUIClip.GetTopRect()返回的是当前GUIClip在上一个GUIClip中的相对位置。
        /// </summary>
        /// <returns></returns>
        public static Rect TopRect_Relative => GUIClip.GetTopRect();



        public static void Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset)
        {
            GUIClip.Push(screenRect, scrollOffset, renderOffset, resetOffset);
        }


        public static void Pop()
        {
            GUIClip.Pop();
        }

        public static Vector2 GetAbsoluteMousePosition()
        {
            return GUIClip.GetAbsoluteMousePosition();
        }
    }
}
