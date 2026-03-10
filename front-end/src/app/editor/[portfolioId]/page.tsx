"use client";

import { useMemo, useState } from "react";
import {
  DndContext,
  closestCenter,
  DragEndEvent,
  PointerSensor,
  useSensor,
  useSensors,
} from "@dnd-kit/core";
import {
  SortableContext,
  arrayMove,
  verticalListSortingStrategy,
} from "@dnd-kit/sortable";
import { SortableSection } from "./sortable-section";
import type { EditorSection } from "./types";

const availableBlocks: EditorSection[] = [
  { id: "hero", type: "hero", label: "Hero" },
  { id: "about", type: "about", label: "About" },
  { id: "experience", type: "experience", label: "Experience" },
  { id: "projects", type: "projects", label: "Projects" },
  { id: "gallery", type: "gallery", label: "Gallery" },
  { id: "contact", type: "contact", label: "Contact" },
];

export default function EditorPage({
  params,
}: {
  params: { portfolioId: string };
}) {
  const portfolioName = useMemo(
    () => `Portfolio #${params.portfolioId}`,
    [params.portfolioId],
  );

  const [sections, setSections] = useState<EditorSection[]>([
    { id: "hero-1", type: "hero", label: "Hero section" },
    { id: "experience-1", type: "experience", label: "Experience" },
  ]);

  const sensors = useSensors(
    useSensor(PointerSensor, {
      activationConstraint: { distance: 5 },
    }),
  );

  const handleDragEnd = (event: DragEndEvent) => {
    const { active, over } = event;

    if (!over || active.id === over.id) return;

    setSections((prev) => {
      const oldIndex = prev.findIndex((item) => item.id === active.id);
      const newIndex = prev.findIndex((item) => item.id === over.id);
      if (oldIndex === -1 || newIndex === -1) return prev;
      return arrayMove(prev, oldIndex, newIndex);
    });
  };

  const handleAddSection = () => {
    const nextIndex = sections.length + 1;
    setSections((prev) => [
      ...prev,
      {
        id: `about-${nextIndex}`,
        type: "about",
        label: `About section ${nextIndex}`,
      },
    ]);
  };

  return (
    <div className="flex min-h-screen flex-col bg-zinc-50 text-zinc-900 dark:bg-black dark:text-zinc-50">
      <header className="flex items-center justify-between border-b border-zinc-200 bg-white px-6 py-3 text-sm dark:border-zinc-800 dark:bg-zinc-950">
        <div className="flex items-center gap-3">
          <a
            href="/dashboard"
            className="rounded-full border border-zinc-200 px-3 py-1 text-xs text-zinc-600 hover:bg-zinc-100 dark:border-zinc-800 dark:text-zinc-300 dark:hover:bg-zinc-900"
          >
            ← Dashboard
          </a>
          <div>
            <div className="text-xs font-semibold uppercase tracking-wide text-zinc-500">
              Editor
            </div>
            <div className="text-sm font-medium">{portfolioName}</div>
          </div>
        </div>
        <div className="flex items-center gap-2">
          <button className="rounded-full border border-zinc-200 px-3 py-1.5 text-xs font-medium text-zinc-700 hover:bg-zinc-100 dark:border-zinc-800 dark:text-zinc-200 dark:hover:bg-zinc-900">
            Xem trước
          </button>
          <button className="rounded-full bg-emerald-500 px-4 py-1.5 text-xs font-semibold text-white shadow-sm hover:bg-emerald-600">
            Publish
          </button>
        </div>
      </header>

      <main className="flex flex-1 overflow-hidden">
        {/* Sidebar trái: block library */}
        <aside className="flex w-60 flex-col border-r border-zinc-200 bg-zinc-50 p-4 text-xs dark:border-zinc-800 dark:bg-zinc-950">
          <div className="mb-3 text-[11px] font-semibold uppercase tracking-wide text-zinc-500">
            Thư viện block
          </div>
          <div className="space-y-1.5">
            {availableBlocks.map((block) => (
              <button
                key={block.id}
                type="button"
                className="flex w-full items-center justify-between rounded-lg bg-white px-2 py-1.5 text-left text-xs text-zinc-700 shadow-sm transition hover:bg-zinc-100 dark:bg-zinc-900 dark:text-zinc-200 dark:hover:bg-zinc-800"
              >
                <span>{block.label}</span>
                <span className="rounded-full bg-zinc-100 px-1.5 py-0.5 text-[10px] text-zinc-500 dark:bg-zinc-800 dark:text-zinc-400">
                  drag
                </span>
              </button>
            ))}
          </div>
        </aside>

        {/* Canvas giữa */}
        <section className="flex flex-1 flex-col overflow-auto bg-zinc-100/70 p-4 dark:bg-zinc-900/60">
          <div className="mb-3 flex items-center justify-between text-xs text-zinc-500">
            <div className="flex items-center gap-2">
              <span className="font-medium text-zinc-600 dark:text-zinc-300">
                Canvas
              </span>
              <span className="rounded-full bg-zinc-200 px-2 py-0.5 text-[10px] text-zinc-600 dark:bg-zinc-800 dark:text-zinc-300">
                Drag & Drop (dnd-kit)
              </span>
            </div>
            <div className="flex items-center gap-1.5">
              <button className="h-7 w-7 rounded-full border border-zinc-300 text-[11px] hover:bg-white dark:border-zinc-700 dark:hover:bg-zinc-800">
                D
              </button>
              <button className="h-7 w-7 rounded-full border border-zinc-300 text-[11px] hover:bg-white dark:border-zinc-700 dark:hover:bg-zinc-800">
                T
              </button>
              <button className="h-7 w-7 rounded-full border border-zinc-300 text-[11px] hover:bg-white dark:border-zinc-700 dark:hover:bg-zinc-800">
                M
              </button>
            </div>
          </div>

          <DndContext
            sensors={sensors}
            collisionDetection={closestCenter}
            onDragEnd={handleDragEnd}
          >
            <div className="mx-auto flex w-full max-w-3xl flex-1 flex-col gap-3 rounded-2xl bg-white p-4 shadow-sm dark:bg-black">
              <SortableContext
                items={sections.map((s) => s.id)}
                strategy={verticalListSortingStrategy}
              >
                {sections.map((section) => (
                  <SortableSection key={section.id} section={section} />
                ))}
              </SortableContext>

              <button
                type="button"
                onClick={handleAddSection}
                className="mt-3 self-center rounded-full bg-zinc-900 px-4 py-1.5 text-xs font-semibold text-zinc-50 hover:bg-zinc-800 dark:bg-zinc-50 dark:text-zinc-900 dark:hover:bg-zinc-200"
              >
                + Thêm section mới
              </button>
            </div>
          </DndContext>
        </section>

        {/* Panel phải: thuộc tính */}
        <aside className="hidden w-72 flex-col border-l border-zinc-200 bg-zinc-50 p-4 text-xs text-zinc-600 dark:border-zinc-800 dark:bg-zinc-950 dark:text-zinc-300 lg:flex">
          <div className="mb-3 text-[11px] font-semibold uppercase tracking-wide text-zinc-500">
            Thuộc tính section
          </div>
          <div className="space-y-3">
            <div>
              <div className="mb-1 text-[11px] font-medium text-zinc-500">
                Tiêu đề section
              </div>
              <div className="h-8 rounded-md border border-zinc-300 bg-white px-2 text-[11px] leading-8 text-zinc-700 dark:border-zinc-700 dark:bg-zinc-950 dark:text-zinc-200">
                Senior Backend Developer
              </div>
            </div>
            <div>
              <div className="mb-1 text-[11px] font-medium text-zinc-500">
                Mô tả ngắn
              </div>
              <div className="h-16 rounded-md border border-zinc-300 bg-white px-2 py-1 text-[11px] leading-5 text-zinc-700 dark:border-zinc-700 dark:bg-zinc-950 dark:text-zinc-200">
                3+ năm kinh nghiệm xây dựng hệ thống tài chính, thanh toán.
              </div>
            </div>
            <div>
              <div className="mb-1 text-[11px] font-medium text-zinc-500">
                Màu chủ đạo
              </div>
              <div className="flex gap-2">
                <span className="h-6 w-6 cursor-pointer rounded-md bg-indigo-500" />
                <span className="h-6 w-6 cursor-pointer rounded-md bg-emerald-500" />
                <span className="h-6 w-6 cursor-pointer rounded-md bg-amber-500" />
              </div>
            </div>
            <div>
              <div className="mb-1 text-[11px] font-medium text-zinc-500">
                Layout
              </div>
              <div className="flex gap-2">
                <div className="h-10 flex-1 cursor-pointer rounded-md border border-zinc-300 bg-white dark:border-zinc-700 dark:bg-zinc-950" />
                <div className="h-10 flex-1 cursor-pointer rounded-md border border-zinc-300 bg-white dark:border-zinc-700 dark:bg-zinc-950" />
              </div>
            </div>
          </div>
          <div className="mt-4 border-t border-zinc-200 pt-3 text-[11px] text-zinc-500 dark:border-zinc-800 dark:text-zinc-400">
            Drag & drop hiện tại mới là demo UI, chưa lưu layout. Sau này sẽ bind
            với Supabase để lưu JSON layout cho từng portfolio.
          </div>
        </aside>
      </main>
    </div>
  );
}

