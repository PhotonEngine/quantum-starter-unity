namespace Quantum
{
	using UnityEngine;
	using Photon.Deterministic;

	public unsafe partial class QPrototypeKCC
	{
#if UNITY_EDITOR
		private void OnDrawGizmosSelected()
		{
			if (Prototype == null)
				return;
			if (Prototype.Settings.IsValid == false)
				return;

			KCCSettings settings = QuantumUnityDB.Global.GetAssetEditorInstance<KCCSettings>(Prototype.Settings);
			if (settings == null)
				return;

			FP capsuleRadius = settings.Radius;
			FP capsuleHeight = settings.Height;

			// At runtime the capsule dimensions can be overridden per entity (KCC.SetRadius(), KCC.SetHeight()), read current values from the frame.
			if (Application.isPlaying == true && TryGetRuntimeShape(out FP runtimeRadius, out FP runtimeHeight) == true)
			{
				capsuleRadius = runtimeRadius;
				capsuleHeight = runtimeHeight;
			}

			float radius = Mathf.Max(0.01f, capsuleRadius.AsFloat);
			float height = Mathf.Max(radius * 2.0f, capsuleHeight.AsFloat);
			float extent = settings.Extent.AsFloat;

			Vector3 basePosition = transform.position;

			Color gizmosColor = Gizmos.color;

			Vector3 baseLow     = basePosition + Vector3.up * radius;
			Vector3 baseHigh    = basePosition + Vector3.up * (height - radius);
			Vector3 offsetFront = Vector3.forward * radius;
			Vector3 offsetBack  = Vector3.back    * radius;
			Vector3 offsetLeft  = Vector3.left    * radius;
			Vector3 offsetRight = Vector3.right   * radius;

			Gizmos.color = Color.green;

			Gizmos.DrawWireSphere(baseLow, radius);
			Gizmos.DrawWireSphere(baseHigh, radius);

			Gizmos.DrawLine(baseLow + offsetFront, baseHigh + offsetFront);
			Gizmos.DrawLine(baseLow + offsetBack,  baseHigh + offsetBack);
			Gizmos.DrawLine(baseLow + offsetLeft,  baseHigh + offsetLeft);
			Gizmos.DrawLine(baseLow + offsetRight, baseHigh + offsetRight);

			if (extent > 0.0f)
			{
				float extendedRadius = radius + extent;

				Gizmos.color = Color.yellow;

				Gizmos.DrawWireSphere(baseLow, extendedRadius);
				Gizmos.DrawWireSphere(baseHigh, extendedRadius);
			}

			Gizmos.color = gizmosColor;
		}

		private bool TryGetRuntimeShape(out FP radius, out FP height)
		{
			radius = default;
			height = default;

			QuantumEntityView entityView = GetComponentInParent<QuantumEntityView>();
			if (entityView == null || entityView.Game == null || entityView.EntityRef.IsValid == false)
				return false;

			Frame frame = entityView.Game.Frames.Predicted;
			if (frame == null)
				return false;

			if (frame.Unsafe.TryGetPointer(entityView.EntityRef, out KCC* kcc) == false)
				return false;

			radius = kcc->Data.Radius;
			height = kcc->Data.Height;
			return true;
		}
#endif
	}
}
