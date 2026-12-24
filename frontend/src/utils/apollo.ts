import type { MutationOptions } from '@apollo/client/core'

type TuyChonNapLaiQueries = Pick<MutationOptions<unknown>, 'refetchQueries' | 'onQueryUpdated'>

export function taoTuyChonNapLaiQueries(queryNames: readonly string[]): TuyChonNapLaiQueries {
  const tenQueries = new Set(queryNames)
  return {
    refetchQueries: 'active',
    onQueryUpdated: (query) =>
      tenQueries.has(query.queryName ?? '') ? query.refetch() : false,
  }
}
