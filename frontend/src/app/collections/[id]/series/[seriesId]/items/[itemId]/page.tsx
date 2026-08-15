import { notFound } from "next/navigation";

import { InstanceView } from "@/components/instance/InstanceView";
import { PageMeta } from "@/components/layout/PageMeta";
import { fetchCollections } from "@/lib/api/collections";
import { fetchItems } from "@/lib/api/items";
import { fetchSeriesById } from "@/lib/api/series";

export default async function InstancePage({
  params,
}: PageProps<"/collections/[id]/series/[seriesId]/items/[itemId]">) {
  const { id, seriesId, itemId } = await params;

  const [collections, series, items] = await Promise.all([
    fetchCollections(),
    fetchSeriesById(seriesId),
    fetchItems(id, seriesId),
  ]);

  const collection = collections.find((c) => c.id === id);
  if (!collection || !series) notFound();

  const index = items.findIndex((i) => i.id === itemId);
  if (index < 0) notFound();
  const item = items[index];

  const base = `/collections/${collection.id}/series/${series.id}/items`;
  const prevHref = index > 0 ? `${base}/${items[index - 1].id}` : null;
  const nextHref = index < items.length - 1 ? `${base}/${items[index + 1].id}` : null;
  const closeHref = `/collections/${collection.id}/series/${series.id}`;

  return (
    <>
      <PageMeta
        breadcrumbs={[
          { label: "Home", href: "/" },
          { label: collection.name, href: `/collections/${collection.id}` },
          { label: series.name, href: closeHref },
          { label: `${item.edition.value} ${item.edition.currency}, ${item.edition.yearPrinted}` },
        ]}
      />
      <section className="mx-auto max-w-6xl">
        <InstanceView
          item={item}
          prevHref={prevHref}
          nextHref={nextHref}
          closeHref={closeHref}
        />
      </section>
    </>
  );
}
