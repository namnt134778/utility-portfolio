"use client";

import { create } from "zustand";
import type { PortfolioBlock, BlockType } from "../types/block.types";

interface EditorStore {
  portfolioId: string | null;
  blocks: PortfolioBlock[];
  selectedBlockId: string | null;
  isDirty: boolean;
  history: PortfolioBlock[][];
  maxHistory: number;

  setPortfolioId: (id: string | null) => void;
  setBlocks: (blocks: PortfolioBlock[]) => void;
  updateBlock: (blockId: string, content: Partial<{ content: string; isVisible: boolean }>) => void;
  addBlock: (blockType: BlockType, sortOrder?: number) => void;
  removeBlock: (blockId: string) => void;
  reorderBlocks: (fromIndex: number, toIndex: number) => void;
  setSelectedBlock: (id: string | null) => void;
  undo: () => void;
  redo: () => void;
  pushHistory: () => void;
  clearDirty: () => void;
}

export const useEditorStore = create<EditorStore>((set, get) => ({
  portfolioId: null,
  blocks: [],
  selectedBlockId: null,
  isDirty: false,
  history: [],
  maxHistory: 50,

  setPortfolioId: (portfolioId) => set({ portfolioId }),

  setBlocks: (blocks) => set({ blocks, isDirty: false }),

  updateBlock: (blockId, partial) => {
    set((state) => {
      const blocks = state.blocks.map((b) =>
        b.id === blockId
          ? {
              ...b,
              content: partial.content ?? b.content,
              isVisible: partial.isVisible ?? b.isVisible,
            }
          : b
      );
      return { blocks, isDirty: true };
    });
  },

  addBlock: (blockType, sortOrder) => {
    const { blocks } = get();
    const order = sortOrder ?? blocks.length;
    const newBlock: PortfolioBlock = {
      id: `temp-${Date.now()}`,
      portfolioId: get().portfolioId ?? "",
      blockType,
      sortOrder: order,
      isVisible: true,
      content: "{}",
      createdAt: new Date().toISOString(),
      updatedAt: new Date().toISOString(),
    };
    const reordered = blocks.map((b) => (b.sortOrder >= order ? { ...b, sortOrder: b.sortOrder + 1 } : b));
    set({ blocks: [...reordered, newBlock].sort((a, b) => a.sortOrder - b.sortOrder), isDirty: true });
  },

  removeBlock: (blockId) => {
    set((state) => ({
      blocks: state.blocks.filter((b) => b.id !== blockId),
      selectedBlockId: state.selectedBlockId === blockId ? null : state.selectedBlockId,
      isDirty: true,
    }));
  },

  reorderBlocks: (fromIndex, toIndex) => {
    set((state) => {
      const blocks = [...state.blocks];
      const [removed] = blocks.splice(fromIndex, 1);
      blocks.splice(toIndex, 0, removed);
      blocks.forEach((b, i) => (b.sortOrder = i));
      return { blocks, isDirty: true };
    });
  },

  setSelectedBlock: (id) => set({ selectedBlockId: id }),

  pushHistory: () => {
    const { blocks, history, maxHistory } = get();
    const next = [...history, blocks].slice(-maxHistory);
    set({ history: next });
  },

  undo: () => {
    const { history, blocks } = get();
    if (history.length === 0) return;
    const prev = history[history.length - 1];
    set({ blocks: prev, history: history.slice(0, -1), isDirty: true });
  },

  redo: () => set({ history: [], isDirty: true }),

  clearDirty: () => set({ isDirty: false }),
}));
