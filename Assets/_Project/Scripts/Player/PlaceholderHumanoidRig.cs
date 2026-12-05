using UnityEngine;
using WildLife.Environment;

namespace WildLife.Player
{
    /// <summary>
    /// PLACEHOLDER ASSET: Articulated primitive-based humanoid rig for Phase 1 vertical slice testing.
    /// Drives procedural Idle, Walk, Run, and Jump animations until replaced by a rigged Mixamo/Blender FBX + Animator.
    /// </summary>
    public class PlaceholderHumanoidRig : MonoBehaviour
    {
        private Transform _visualRoot;
        private Transform _hips;
        private Transform _torso;
        private Transform _head;
        private Transform _leftArm;
        private Transform _rightArm;
        private Transform _leftLeg;
        private Transform _rightLeg;
        private float _animPhase;

        public void BuildPlaceholderAvatar()
        {
            _visualRoot = new GameObject("PlaceholderHumanoidVisual").transform;
            _visualRoot.SetParent(transform, false);

            Material jacketMat = ProceduralTerrainBuilder.CreateUrpCompatibleMaterial(new Color(0.24f, 0.35f, 0.27f), 0.15f);
            Material pantsMat  = ProceduralTerrainBuilder.CreateUrpCompatibleMaterial(new Color(0.25f, 0.21f, 0.17f), 0.12f);
            Material skinMat   = ProceduralTerrainBuilder.CreateUrpCompatibleMaterial(new Color(0.84f, 0.65f, 0.52f), 0.22f);
            Material packMat   = ProceduralTerrainBuilder.CreateUrpCompatibleMaterial(new Color(0.38f, 0.30f, 0.20f), 0.15f);

            _hips = new GameObject("Hips").transform;
            _hips.SetParent(_visualRoot, false);
            _hips.localPosition = new Vector3(0f, 0.92f, 0f);

            _torso = CreatePart("Torso", PrimitiveType.Capsule, _hips, new Vector3(0f, 0.32f, 0f), new Vector3(0.42f, 0.36f, 0.28f), jacketMat);
            CreatePart("Backpack", PrimitiveType.Cube, _torso, new Vector3(0f, 0.05f, -0.58f), new Vector3(0.75f, 0.95f, 0.55f), packMat);

            _head = CreatePart("Head", PrimitiveType.Sphere, _hips, new Vector3(0f, 0.78f, 0f), new Vector3(0.26f, 0.30f, 0.26f), skinMat);

            _leftArm  = CreateLimb("LeftArm",  _hips, new Vector3(-0.28f, 0.52f, 0f), new Vector3(0.11f, 0.30f, 0.11f), jacketMat);
            _rightArm = CreateLimb("RightArm", _hips, new Vector3( 0.28f, 0.52f, 0f), new Vector3(0.11f, 0.30f, 0.11f), jacketMat);
            _leftLeg  = CreateLimb("LeftLeg",  _hips, new Vector3(-0.11f, 0.0f,  0f), new Vector3(0.14f, 0.44f, 0.14f), pantsMat);
            _rightLeg = CreateLimb("RightLeg", _hips, new Vector3( 0.11f, 0.0f,  0f), new Vector3(0.14f, 0.44f, 0.14f), pantsMat);
        }

        public void SetFirstPersonVisibility(bool isFirstPerson)
        {
            if (_visualRoot != null) _visualRoot.gameObject.SetActive(!isFirstPerson);
        }

        public void Animate(float speedRatio, bool isSprinting, bool isGrounded, float dt)
        {
            if (_hips == null) return;

            if (!isGrounded)
            {
                // Jump pose
                _leftLeg.localRotation = Quaternion.Euler(-28f, 0f, 0f);
                _rightLeg.localRotation = Quaternion.Euler(22f, 0f, 0f);
                _leftArm.localRotation = Quaternion.Euler(-40f, 0f, -15f);
                _rightArm.localRotation = Quaternion.Euler(-40f, 0f, 15f);
                return;
            }

            if (speedRatio > 0.08f)
            {
                float freq = isSprinting ? 11.5f : 7.5f;
                float amp = isSprinting ? 48f : 32f;
                _animPhase += dt * freq * Mathf.Clamp(speedRatio, 0.4f, 1.2f);
                float swing = Mathf.Sin(_animPhase) * amp;

                _hips.localPosition = new Vector3(0f, 0.92f + Mathf.Abs(Mathf.Sin(_animPhase)) * (isSprinting ? 0.06f : 0.03f), 0f);
                _leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
                _rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
                _leftArm.localRotation = Quaternion.Euler(-swing * 0.75f, 0f, 0f);
                _rightArm.localRotation = Quaternion.Euler(swing * 0.75f, 0f, 0f);
            }
            else
            {
                // Idle breathing
                float breath = Mathf.Sin(Time.time * 2.2f);
                _hips.localPosition = new Vector3(0f, 0.92f + breath * 0.012f, 0f);
                _leftLeg.localRotation = Quaternion.Slerp(_leftLeg.localRotation, Quaternion.identity, dt * 8f);
                _rightLeg.localRotation = Quaternion.Slerp(_rightLeg.localRotation, Quaternion.identity, dt * 8f);
                _leftArm.localRotation = Quaternion.Slerp(_leftArm.localRotation, Quaternion.Euler(0f, 0f, -4f), dt * 8f);
                _rightArm.localRotation = Quaternion.Slerp(_rightArm.localRotation, Quaternion.Euler(0f, 0f, 4f), dt * 8f);
            }
        }

        private Transform CreatePart(string name, PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go.transform;
        }

        private Transform CreateLimb(string name, Transform parent, Vector3 pivotPos, Vector3 limbScale, Material mat)
        {
            Transform pivot = new GameObject(name + "Pivot").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = pivotPos;
            CreatePart(name, PrimitiveType.Capsule, pivot, new Vector3(0f, -limbScale.y, 0f), limbScale, mat);
            return pivot;
        }
    }
}
