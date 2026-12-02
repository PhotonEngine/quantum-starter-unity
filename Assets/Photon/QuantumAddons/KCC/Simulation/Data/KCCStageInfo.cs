namespace Quantum
{
	using System;
	using System.Collections.Generic;
	using Photon.Deterministic;
	using Quantum.Collections;

	/// <summary>
	/// Tracks processors participating in the current KCC update and their execution in stages (IBeforeMove, IAfterMoveStep, IAfterMove).
	/// The set of processors is collected and priority-sorted once at the beginning of <c>KCC.Update()</c> from KCCSettings, tracked collisions and registered modifiers.
	/// Use the query and suppression methods from within processor callbacks; the lifecycle methods (<c>Reset()</c>, <c>CacheProcessors()</c>, <c>PrepareStageProcessors()</c>) are called by the KCC and should not be used directly.
	/// </summary>
	public sealed unsafe class KCCStageInfo
	{
		/// <summary>
		/// Processors pending execution in the current stage, sorted by priority (highest first).
		/// Suppressed entries are set to null. Refreshed from a private cached set before every stage. Do not modify directly, use suppression methods instead.
		/// </summary>
		public List<KCCProcessor> Processors = new List<KCCProcessor>();
		/// <summary>
		/// Registration info for processors in <c>Processors</c> (parallel list, same indexing).
		/// </summary>
		public List<KCCProcessorInfo> ProcessorInfos = new List<KCCProcessorInfo>();

		private List<KCCProcessor>     _cachedProcessors     = new List<KCCProcessor>();
		private List<KCCProcessorInfo> _cachedProcessorInfos = new List<KCCProcessorInfo>();

		[ThreadStatic]
		private static FP[] _sortPriorities;

		/// <summary>
		/// Returns <c>true</c> if any processor pending execution in the current stage is of type <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Processor or interface type to look for.</typeparam>
		public bool HasProcessor<T>() where T : class
		{
			for (int i = 0, count = Processors.Count; i < count; ++i)
			{
				if (Processors[i] is T)
					return true;
			}

			return false;
		}

		/// <summary>
		/// Returns the first processor of type <typeparamref name="T"/> pending execution in the current stage (in priority order).
		/// </summary>
		/// <typeparam name="T">Processor or interface type to look for.</typeparam>
		/// <param name="processor">First matching processor, null if not found.</param>
		/// <param name="processorInfo">Registration info of the matching processor, default if not found.</param>
		/// <returns><c>True</c> if a matching processor was found.</returns>
		public bool TryGetProcessor<T>(out T processor, out KCCProcessorInfo processorInfo) where T : class
		{
			for (int i = 0, count = Processors.Count; i < count; ++i)
			{
				if (Processors[i] is T targetProcessor)
				{
					processor     = targetProcessor;
					processorInfo = ProcessorInfos[i];

					return true;
				}
			}

			processor     = default;
			processorInfo = default;

			return false;
		}

		/// <summary>
		/// Suppress execution of a processor (all registrations - Settings/Collision/Modifier) in the current stage (e.g. IBeforeMove).
		/// Following stages of the current update are not affected.
		/// </summary>
		/// <param name="processor">Processor instance to suppress.</param>
		public void SuppressProcessor(KCCProcessor processor)
		{
			for (int i = 0, count = Processors.Count; i < count; ++i)
			{
				if (ReferenceEquals(Processors[i], processor) == true)
				{
					Processors[i]     = default;
					ProcessorInfos[i] = default;
				}
			}
		}

		/// <summary>
		/// Suppress execution of a single processor registration in the current stage and all remaining stages of the current update.
		/// The registration is identified by its KCCProcessorInfo, so other registrations of the same processor asset keep executing.
		/// Note: processors registered via KCCSettings all share KCCProcessorInfo.Default and are suppressed together.
		/// Similarly, modifiers registered without an entity share the same info and are suppressed together.
		/// Suppression is reset by the next KCC.Update().
		/// </summary>
		/// <param name="processorInfo">Registration info identifying the processor registration to suppress (compared by value).</param>
		public void SuppressProcessor(KCCProcessorInfo processorInfo)
		{
			if (processorInfo == null)
				return;

			for (int i = 0, count = ProcessorInfos.Count; i < count; ++i)
			{
				if (processorInfo.Equals(ProcessorInfos[i]) == true)
				{
					Processors[i]     = default;
					ProcessorInfos[i] = default;
				}
			}

			for (int i = 0, count = _cachedProcessorInfos.Count; i < count; ++i)
			{
				if (processorInfo.Equals(_cachedProcessorInfos[i]) == true)
				{
					_cachedProcessors[i]     = default;
					_cachedProcessorInfos[i] = default;
				}
			}
		}

		/// <summary>
		/// Suppress execution of all processors of type <typeparamref name="T"/> in the current stage (e.g. IBeforeMove).
		/// Following stages of the current update are not affected.
		/// </summary>
		/// <typeparam name="T">Processor or interface type to suppress.</typeparam>
		public void SuppressProcessors<T>() where T : class
		{
			for (int i = 0, count = Processors.Count; i < count; ++i)
			{
				if (Processors[i] is T)
				{
					Processors[i]     = default;
					ProcessorInfos[i] = default;
				}
			}
		}

		/// <summary>
		/// Clears cached and stage processor lists. Called by the KCC when preparing/returning <c>KCCContext</c>. Do not use directly.
		/// </summary>
		public void Reset()
		{
			_cachedProcessors.Clear();
			_cachedProcessorInfos.Clear();

			Processors.Clear();
			ProcessorInfos.Clear();
		}

		/// <summary>
		/// Collects processors from <c>KCCSettings</c>, tracked collisions and registered modifiers, and sorts them by priority (highest first).
		/// Called by the KCC once at the beginning of <c>KCC.Update()</c>; the set is fixed for the whole update. Do not use directly.
		/// </summary>
		/// <param name="context">Reference to KCC context.</param>
		public void CacheProcessors(KCCContext context)
		{
			_cachedProcessors.Clear();
			_cachedProcessorInfos.Clear();

			List<KCCProcessor> runtimeProcessors = context.Settings.RuntimeProcessors;
			for (int i = 0, count = runtimeProcessors.Count; i < count; ++i)
			{
				_cachedProcessors.Add(runtimeProcessors[i]);
				_cachedProcessorInfos.Add(KCCProcessorInfo.Default);
			}

			Frame frame = context.Frame;

			QList<KCCCollision> collisions = frame.ResolveList(context.KCC->Collisions);
			for (int i = 0, count = collisions.Count; i < count; ++i)
			{
				KCCCollision collision = collisions[i];
				if (KCCUtility.ResolveProcessor(frame, collision.Processor, out KCCProcessor processor) == true)
				{
					_cachedProcessors.Add(processor);
					_cachedProcessorInfos.Add(collision.GetProcessorInfo());
				}
			}

			QList<KCCModifier> modifiers = frame.ResolveList(context.KCC->Modifiers);
			for (int i = 0, count = modifiers.Count; i < count; ++i)
			{
				KCCModifier modifier = modifiers[i];
				if (KCCUtility.ResolveProcessor(frame, modifier.Processor, out KCCProcessor processor) == true)
				{
					_cachedProcessors.Add(processor);
					_cachedProcessorInfos.Add(modifier.GetProcessorInfo());
				}
			}

			SortProcessors(context, _cachedProcessors, _cachedProcessorInfos);
		}

		/// <summary>
		/// Refreshes <c>Processors</c> and <c>ProcessorInfos</c> from the cached set, reverting per-stage suppression.
		/// Called by the KCC before each stage (IBeforeMove, IAfterMoveStep, IAfterMove). Do not use directly.
		/// </summary>
		public void PrepareStageProcessors()
		{
			Processors.Clear();
			Processors.AddRange(_cachedProcessors);

			ProcessorInfos.Clear();
			ProcessorInfos.AddRange(_cachedProcessorInfos);
		}

		private static void SortProcessors(KCCContext context, List<KCCProcessor> processors, List<KCCProcessorInfo> processorInfos)
		{
			int count = processors.Count;
			if (count <= 1)
				return;

			if (_sortPriorities == null || _sortPriorities.Length < count)
			{
				_sortPriorities = new FP[count * 2];
			}

			bool             isSorted = false;
			int              leftIndex;
			FP               leftPriority;
			KCCProcessor     leftProcessor;
			KCCProcessorInfo leftProcessorInfo;
			int              rightIndex;
			FP               rightPriority;
			KCCProcessor     rightProcessor;
			KCCProcessorInfo rightProcessorInfo;

			for (int i = 0; i < count; ++i)
			{
				_sortPriorities[i] = processors[i].GetPriority(context, processorInfos[i]);
			}

			while (isSorted == false)
			{
				isSorted = true;

				leftIndex     = 0;
				rightIndex    = 1;
				leftPriority = _sortPriorities[leftIndex];

				while (rightIndex < count)
				{
					rightPriority = _sortPriorities[rightIndex];

					if (leftPriority >= rightPriority)
					{
						leftPriority = rightPriority;
					}
					else
					{
						_sortPriorities[leftIndex]  = rightPriority;
						_sortPriorities[rightIndex] = leftPriority;

						leftProcessor      = processors[leftIndex];
						leftProcessorInfo  = processorInfos[leftIndex];
						rightProcessor     = processors[rightIndex];
						rightProcessorInfo = processorInfos[rightIndex];

						processors[leftIndex]      = rightProcessor;
						processorInfos[leftIndex]  = rightProcessorInfo;
						processors[rightIndex]     = leftProcessor;
						processorInfos[rightIndex] = leftProcessorInfo;

						isSorted = false;
					}

					++leftIndex;
					++rightIndex;
				}
			}
		}
	}
}
