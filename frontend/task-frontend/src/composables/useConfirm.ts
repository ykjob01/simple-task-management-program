import { ref } from 'vue'

export function useConfirm() {
  const isOpen = ref(false)
  const message = ref('')
  const resolvePromise = ref<((value: boolean) => void) | null>(null)

  function confirm(msg: string): Promise<boolean> {
    message.value = msg
    isOpen.value = true

    return new Promise((resolve) => {
      resolvePromise.value = resolve
    })
  }

  function handleConfirm() {
    if (resolvePromise.value) {
      resolvePromise.value(true)
    }
    isOpen.value = false
  }

  function handleCancel() {
    if (resolvePromise.value) {
      resolvePromise.value(false)
    }
    isOpen.value = false
  }

  return {
    isOpen,
    message,
    confirm,
    handleConfirm,
    handleCancel
  }
}