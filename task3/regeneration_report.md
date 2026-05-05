## Зміна у DSL

Було у `payment_retry_fsm_v1.json`: модель `PaymentRetryFlow` версії `1.0.0` мала 5 states, 5 events і 5 transitions.

Стало у `payment_retry_fsm_v2.json`: модель має 6 states, 7 events і 7 transitions.

Конкретні додавання:

- Додано state `ManualReview`.
- Додано event `NeedReview`.
- Додано event `ApproveReview`.
- Додано transition `Created + NeedReview -> ManualReview`.
- Додано transition `ManualReview + ApproveReview -> Authorized`.

## Які generated-файли змінилися

`generated_after/GeneratedPaymentRetryRuntime.cs` порівняно з `generated_before/GeneratedPaymentRetryRuntime.cs`:

- У `TransitionMap` додано рядок `[("Created", "NeedReview")] = "ManualReview"`.
- У `TransitionMap` додано рядок `[("ManualReview", "ApproveReview")] = "Authorized"`.
- Метод `Next(state, event)` не змінювався вручну: він автоматично працює з оновленою transition map.

`generated_after/GeneratedPaymentRetryTests.cs` порівняно з `generated_before/GeneratedPaymentRetryTests.cs`:

- Додано valid-тест `NeedReview_From_Created_To_ManualReview`.
- Додано valid-тест `ApproveReview_From_ManualReview_To_Authorized`.
- Додано invalid/policy перевірки для нових переходів, зокрема `Invalid_ApproveReview_InsteadOf_NeedReview_From_Created_UsesPolicy` і `Invalid_Authorize_InsteadOf_ApproveReview_From_ManualReview_UsesPolicy`.
- `UnknownTransition_Uses_fail_fast_Policy` залишився, бо `unknownPolicy` не змінювався.

## Чому саме ці файли змінилися

Причинно-наслідковий ланцюжок такий: новий state/event/transition у DSL -> нові записи в generated runtime `TransitionMap` -> нові valid-тести для дозволених переходів -> нові invalid-тести для перевірки `unknownPolicy`.

Ручних змін у generated-файлах не потрібно. Якщо змінити тільки JSON-модель і повторити запуск CLI, артефакти у `generated_after/` відтворюються автоматично.
