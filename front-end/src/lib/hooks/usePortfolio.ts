"use client";

import { useCallback, useState } from "react";
import * as portfolioApi from "../api/portfolio.api";
import type { Portfolio, CreatePortfolioDto, UpdatePortfolioDto } from "../types/portfolio.types";

export function usePortfolio() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const getMyPortfolios = useCallback(async () => {
    setLoading(true);
    setError(null);
    const res = await portfolioApi.getMyPortfolios();
    setLoading(false);
    if (!res.success) setError(res.message ?? "Failed");
    return res;
  }, []);

  const getById = useCallback(async (id: string) => {
    setLoading(true);
    setError(null);
    const res = await portfolioApi.getPortfolioById(id);
    setLoading(false);
    if (!res.success) setError(res.message ?? "Failed");
    return res;
  }, []);

  const getBySlug = useCallback(async (slug: string) => {
    setLoading(true);
    setError(null);
    const res = await portfolioApi.getPortfolioBySlug(slug);
    setLoading(false);
    if (!res.success) setError(res.message ?? "Failed");
    return res;
  }, []);

  const create = useCallback(async (dto: CreatePortfolioDto) => {
    setLoading(true);
    setError(null);
    const res = await portfolioApi.createPortfolio(dto);
    setLoading(false);
    if (!res.success) setError(res.message ?? "Failed");
    return res;
  }, []);

  const update = useCallback(async (id: string, dto: UpdatePortfolioDto) => {
    setLoading(true);
    setError(null);
    const res = await portfolioApi.updatePortfolio(id, dto);
    setLoading(false);
    if (!res.success) setError(res.message ?? "Failed");
    return res;
  }, []);

  const remove = useCallback(async (id: string) => {
    setLoading(true);
    setError(null);
    const res = await portfolioApi.deletePortfolio(id);
    setLoading(false);
    if (!res.success) setError(res.message ?? "Failed");
    return res;
  }, []);

  const publish = useCallback(async (id: string) => {
    setLoading(true);
    setError(null);
    const res = await portfolioApi.publishPortfolio(id);
    setLoading(false);
    if (!res.success) setError(res.message ?? "Failed");
    return res;
  }, []);

  const duplicate = useCallback(async (id: string) => {
    setLoading(true);
    setError(null);
    const res = await portfolioApi.duplicatePortfolio(id);
    setLoading(false);
    if (!res.success) setError(res.message ?? "Failed");
    return res;
  }, []);

  return {
    getMyPortfolios,
    getById,
    getBySlug,
    create,
    update,
    remove,
    publish,
    duplicate,
    loading,
    error,
  };
}
