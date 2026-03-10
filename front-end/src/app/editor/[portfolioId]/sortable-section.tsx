import { useSortable } from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";

import type { EditorSection } from "./types";

export function SortableSection({ section }: { section: EditorSection }) {
  const { attributes, listeners, setNodeRef, transform, transition } =
    useSortable({
      id: section.id,
    });

  const style = {
    transform: CSS.Transform.toString(transform),
    transition,
  };

  return (
    <div
      ref={setNodeRef}
      style={style}
      className="rounded-lg border border-dashed border-zinc-300 bg-zinc-50 p-3 text-xs text-zinc-500 shadow-sm dark:border-zinc-700 dark:bg-zinc-900 dark:text-zinc-300"
    >
      <div className="mb-2 flex items-center justify-between">
        <div className="flex items-center gap-2">
          <button
            type="button"
            {...attributes}
            {...listeners}
            className="flex h-6 w-6 cursor-grab items-center justify-center rounded-full border border-zinc-300 bg-white text-[11px] text-zinc-500 hover:bg-zinc-100 active:cursor-grabbing dark:border-zinc-700 dark:bg-zinc-950 dark:text-zinc-300 dark:hover:bg-zinc-800"
          >
            ☰
          </button>
          <span className="text-[11px] font-semibold uppercase tracking-wide text-zinc-500">
            {section.label}
          </span>
        </div>
        <button className="h-6 rounded-full border border-zinc-300 px-2 text-[11px] text-zinc-500 hover:bg-zinc-100 dark:border-zinc-700 dark:hover:bg-zinc-800">
          + Block
        </button>
      </div>
      <div className="space-y-1.5">
        <div className="h-4 w-40 rounded-full bg-zinc-200 dark:bg-zinc-800" />
        <div className="h-3 w-52 rounded-full bg-zinc-100 dark:bg-zinc-900" />
        <div className="h-3 w-44 rounded-full bg-zinc-100 dark:bg-zinc-900" />
      </div>
    </div>
  );
}

