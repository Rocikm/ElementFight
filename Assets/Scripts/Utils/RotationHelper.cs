using UnityEngine;

public static class RotationHelper
{
    public static Quaternion GetHorizontalRotation(Transform owner)
    {
        Vector3 horizontalForward =
            Vector3.ProjectOnPlane(owner.forward, Vector3.up);

        // Handle the owner pointing almost exactly upward or downward.
        if (horizontalForward.sqrMagnitude < 0.0001f)
        {
            Vector3 horizontalRight =
                Vector3.ProjectOnPlane(owner.right, Vector3.up);

            if (horizontalRight.sqrMagnitude < 0.0001f)
            {
                return Quaternion.identity;
            }

            horizontalForward = Vector3.Cross(horizontalRight, Vector3.up);
        }

        return Quaternion.LookRotation(horizontalForward.normalized,Vector3.up);
    }
}
