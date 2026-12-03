#if DEBUG
using OutwardBasicChatCommands.Tests.Utilities;
using OutwardBasicChatCommands.Utility.Data;
using OutwardBasicChatCommands.Utility.Helpers;
using UnityEngine;

namespace OutwardBasicChatCommands.Tests.Commands
{
    [Category("NoClip")]
    public static class NoClipCameraRigTests
    {
        [Test]
        public static void NoClipCameraRig_FlightPose_PreservesWorldOrientation()
        {
            GameObject cameraRoot = new GameObject(NoClipCameraRig.VerticalHolderName + " (root)");
            GameObject holder = new GameObject(NoClipCameraRig.VerticalHolderName);
            holder.transform.SetParent(cameraRoot.transform);

            try
            {
                cameraRoot.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
                holder.transform.localRotation = Quaternion.Euler(30f, 0f, 0f);
                Quaternion reference = cameraRoot.transform.rotation * holder.transform.localRotation;

                float yaw;
                float pitch;
                NoClipCameraRig.ReadPose(cameraRoot.transform, holder.transform, out yaw, out pitch);

                Assert.AreEqual(45, RoundAngle(yaw), "Yaw must be read from the camera root");
                Assert.AreEqual(30, RoundAngle(pitch), "Pitch must be read from the vertical holder");

                NoClipCameraRig.WriteFlightPose(cameraRoot.transform, holder.transform, yaw, pitch);

                Assert.AreEqual(0, RoundAngle(holder.transform.localEulerAngles.x),
                    "Flight pose must move the pitch off the vertical holder");
                Assert.IsTrue(
                    Quaternion.Angle(reference, cameraRoot.transform.rotation * holder.transform.localRotation) < 0.01f,
                    "Flight pose must not change the camera's world orientation");
            }
            finally
            {
                Object.Destroy(cameraRoot);
            }
        }

        [Test]
        public static void NoClipCameraRig_ReadPose_WithoutHolder_FallsBackToRootEulerX()
        {
            GameObject cameraRoot = new GameObject("NoClipPoseFallbackTest");

            try
            {
                cameraRoot.transform.rotation = Quaternion.Euler(20f, 90f, 0f);

                float yaw;
                float pitch;
                NoClipCameraRig.ReadPose(cameraRoot.transform, null, out yaw, out pitch);

                Assert.AreEqual(90, RoundAngle(yaw), "Yaw must be read from the camera root");
                Assert.AreEqual(20, RoundAngle(pitch), "Pitch must fall back to the camera root when no holder exists");
            }
            finally
            {
                Object.Destroy(cameraRoot);
            }
        }

        [Test]
        public static void NoClipCameraRig_RestoreHolderRotation_ReappliesCapturedPitch()
        {
            GameObject cameraRoot = new GameObject(NoClipCameraRig.VerticalHolderName + " (root)");
            GameObject holder = new GameObject(NoClipCameraRig.VerticalHolderName);
            holder.transform.SetParent(cameraRoot.transform);

            try
            {
                cameraRoot.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                holder.transform.localRotation = Quaternion.Euler(25f, 0f, 0f);
                Quaternion reference = cameraRoot.transform.rotation * holder.transform.localRotation;

                float yaw;
                float pitch;
                NoClipCameraRig.ReadPose(cameraRoot.transform, holder.transform, out yaw, out pitch);
                NoClipCameraRig.WriteFlightPose(cameraRoot.transform, holder.transform, yaw, pitch);

                cameraRoot.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                holder.transform.localEulerAngles = new Vector3(pitch, 0f, 0f);

                Assert.IsTrue(
                    Quaternion.Angle(reference, cameraRoot.transform.rotation * holder.transform.localRotation) < 0.01f,
                    "Restoring the captured holder rotation must recover the camera's world orientation");
            }
            finally
            {
                Object.Destroy(cameraRoot);
            }
        }

        [Test]
        public static void NoClipCameraSnapshot_RoundTripsRestoreFields()
        {
            NoClipCameraSnapshot snapshot = new NoClipCameraSnapshot
            {
                HolderLocalEuler = new Vector3(25f, 0f, 0f),
                CameraChildLocalPosition = new Vector3(0f, 1.24f, -2.5f)
            };

            Assert.IsTrue(Mathf.Abs(snapshot.HolderLocalEuler.x - 25f) < 0.01f,
                "Holder pitch must survive the snapshot round-trip");
            Assert.IsTrue(Mathf.Abs(snapshot.CameraChildLocalPosition.z - -2.5f) < 0.01f,
                "Camera child offset must survive the snapshot round-trip");
        }

        [Test]
        public static void CameraRestoreGrace_NullCameraIsSafe()
        {
            CameraRestoreGrace.Start(null);
            Assert.IsTrue(true);
        }

        [Test]
        public static void NoClipCameraRig_RebaseShaker_NullCameraIsSafe()
        {
            NoClipCameraRig.RebaseShaker(null);
            Assert.IsTrue(true);
        }

        [Test]
        public static void NoClipCameraRig_RebaseShaker_RebasesRealPoseFromChild()
        {
            GameObject cameraRoot = new GameObject("RebaseTestRoot");
            GameObject child = new GameObject("RebaseTestChild");
            child.transform.SetParent(cameraRoot.transform);

            try
            {
                Camera cam = child.AddComponent<Camera>();
                CameraShaker shaker = child.AddComponent<CameraShaker>();
                child.transform.localPosition = new Vector3(0f, 1.24f, -2.5f);

                NoClipCameraRig.RebaseShaker(cam);

                Assert.IsTrue(Mathf.Abs(shaker.RealPosition.x - 0f) < 0.01f,
                    "RealPosition.x must track the child camera local position");
                Assert.IsTrue(Mathf.Abs(shaker.RealPosition.y - 1.24f) < 0.01f,
                    "RealPosition.y must track the child camera local position");
                Assert.IsTrue(Mathf.Abs(shaker.RealPosition.z - -2.5f) < 0.01f,
                    "RealPosition.z must track the child camera local position");
            }
            finally
            {
                Object.Destroy(cameraRoot);
            }
        }

        [Test]
        public static void NoClipCameraRig_RebaseShaker_NoShakerComponentIsSafe()
        {
            GameObject holder = new GameObject("RebaseHolder");
            GameObject child = new GameObject("RebaseChildNoShaker");
            child.transform.SetParent(holder.transform);

            try
            {
                child.AddComponent<Camera>();

                NoClipCameraRig.RebaseShaker(child.GetComponent<Camera>());

                Assert.IsTrue(true);
            }
            finally
            {
                Object.Destroy(holder);
            }
        }

        private static int RoundAngle(float degrees)
        {
            return Mathf.RoundToInt(Mathf.DeltaAngle(0f, degrees));
        }
    }
}
#endif
