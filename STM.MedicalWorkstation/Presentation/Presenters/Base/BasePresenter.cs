using System;

namespace STM.MedicalWorkstation.Presentation.Presenters.Base
{
    public abstract class BasePresenter<TView> where TView : class
    {
        protected TView View { get; private set; }

        protected BasePresenter(TView view)
        {
            if (view == null)
                throw new ArgumentNullException(nameof(view));

            View = view;
        }

        public virtual void Initialize()
        {
            // Override in derived classes for initialization logic
        }

        public virtual void Dispose()
        {
            View = null;
        }
    }
}

