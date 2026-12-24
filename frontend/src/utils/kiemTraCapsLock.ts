interface SuKienCoModifierState extends Event {
  getModifierState: (modifier: string) => boolean
}

function laSuKienCoModifierState(event: Event): event is SuKienCoModifierState {
  return 'getModifierState' in event && typeof event.getModifierState === 'function'
}

export function kiemTraCapsLock(event: Event): boolean {
  return laSuKienCoModifierState(event) && event.getModifierState('CapsLock')
}
